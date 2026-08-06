import { Injectable, OnModuleInit, OnModuleDestroy } from '@nestjs/common';
import Redis from 'ioredis';

@Injectable()
export class RedisService implements OnModuleInit, OnModuleDestroy {
  private client: Redis;

  onModuleInit() {
    this.client = new Redis({
      host: process.env.REDIS_HOST || 'localhost',
      port: Number(process.env.REDIS_PORT) || 6379,
    });
  }

  onModuleDestroy() {
    this.client.disconnect();
  }

  /**
   * 1. Live Location (GeoSpatial)
   * Command: GEOADD race:live_positions <lon> <lat> <runner_id>
   */
  async addLivePosition(runnerId: string, longitude: number, latitude: number) {
    return this.client.geoadd('race:live_positions', longitude, latitude, runnerId);
  }

  /**
   * Obtener todas las ubicaciones en vivo para mapas (GeoSpatial)
   */
  async getAllLivePositions() {
    // Retorna todos los corredores guardados en la clave de geo pos
    const keys = await this.client.zrange('race:live_positions', 0, -1);
    if (!keys || keys.length === 0) return [];
    
    const positions = await Promise.all(
      keys.map(async (runnerId) => {
        const pos = await this.client.geopos('race:live_positions', runnerId);
        if (pos && pos[0]) {
          return {
            runnerId,
            longitude: parseFloat(pos[0][0]),
            latitude: parseFloat(pos[0][1]),
          };
        }
        return null;
      }),
    );
    return positions.filter(Boolean);
  }

  /**
   * 2. Live Ranking (Sorted Sets)
   * Command: ZADD race:leaderboard:<category> <timestamp_score> <runner_id>
   */
  async updateLeaderboard(category: string, score: number, runnerId: string) {
    const key = `race:leaderboard:${category}`;
    return this.client.zadd(key, score, runnerId);
  }

  /**
   * Consultar Top N del Leaderboard en < 50ms
   */
  async getTopLeaderboard(category: string, limit: number = 10) {
    const key = `race:leaderboard:${category}`;
    // Usamos ZRANGE con el menor score primero (menor tiempo = mejor ranking)
    const result = await this.client.zrange(key, 0, limit - 1, 'WITHSCORES');
    const leaderboard: Array<{ runnerId: string; score: number; rank: number }> = [];
    
    for (let i = 0; i < result.length; i += 2) {
      leaderboard.push({
        runnerId: result[i],
        score: parseFloat(result[i + 1]),
        rank: Math.floor(i / 2) + 1,
      });
    }
    return leaderboard;
  }

  /**
   * 3. Runner Payload (JSON Cache)
   * Key: runner:detail:<id>
   */
  async setRunnerDetail(runnerId: string, payload: any) {
    const key = `runner:detail:${runnerId}`;
    return this.client.set(key, JSON.stringify(payload));
  }

  async getRunnerDetail(runnerId: string) {
    const key = `runner:detail:${runnerId}`;
    const data = await this.client.get(key);
    return data ? JSON.parse(data) : null;
  }
}
