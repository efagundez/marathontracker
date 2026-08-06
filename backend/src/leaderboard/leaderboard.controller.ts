import { Controller, Get, Query } from '@nestjs/common';
import { RedisService } from '../redis/redis.service';

@Controller('leaderboard')
export class LeaderboardController {
  constructor(private readonly redisService: RedisService) {}

  @Get()
  async getTop10(@Query('category') category: string = 'General') {
    const startTime = Date.now();
    
    // Consulta directa a los Sorted Sets de Redis
    const topRunners = await this.redisService.getTopLeaderboard(category, 10);
    
    // Obtener detalles adicionales en caché para cada corredor
    const detailedLeaderboard = await Promise.all(
      topRunners.map(async (entry) => {
        const detail = await this.redisService.getRunnerDetail(entry.runnerId);
        return {
          rank: entry.rank,
          runnerId: entry.runnerId,
          score: entry.score,
          detail: detail || { name: `Runner ${entry.runnerId.substring(0, 5)}` },
        };
      }),
    );

    const latencyMs = Date.now() - startTime;

    return {
      category,
      latencyMs,
      count: detailedLeaderboard.length,
      data: detailedLeaderboard,
    };
  }
}
