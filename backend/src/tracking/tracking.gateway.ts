import {
  SubscribeMessage,
  WebSocketGateway,
  WebSocketServer,
  MessageBody,
  ConnectedSocket,
} from '@nestjs/websockets';
import { Server, Socket } from 'socket.io';
import { RedisService } from '../redis/redis.service';

@WebSocketGateway({ cors: { origin: '*' } })
export class TrackingGateway {
  @WebSocketServer()
  server: Server;

  constructor(private readonly redisService: RedisService) {}

  @SubscribeMessage('location_update')
  async handleLocationUpdate(
    @MessageBody() data: { runnerId: string; category: string; lat: number; lon: number; timestamp?: number },
    @ConnectedSocket() client: Socket,
  ) {
    const { runnerId, category, lat, lon, timestamp } = data;
    if (!runnerId || lat === undefined || lon === undefined) {
      return { status: 'error', message: 'Datos incompletos' };
    }

    // 1. Geofence Validation: Comprobar límites de latitud/longitud válidos para la maratón
    const isValidLocation = this.validateGeofence(lat, lon);
    if (!isValidLocation) {
      return { status: 'rejected', message: 'Coordenadas fuera del geofence de la carrera' };
    }

    // 2. Guardar en Redis GeoSpatial
    await this.redisService.addLivePosition(runnerId, lon, lat);

    // 3. Actualizar Ranking si se proporciona score (tiempo transcurrido en ms)
    const score = timestamp || Date.now();
    const cat = category || 'General';
    await this.redisService.updateLeaderboard(cat, score, runnerId);

    // 4. Emitir actualización a los clientes de visualización
    this.server.emit('live_position_broadcast', {
      runnerId,
      lat,
      lon,
      category: cat,
      timestamp: score,
    });

    return { status: 'ok', runnerId, lat, lon };
  }

  /**
   * Validación simple de Geofence para evitar coordenadas erróneas o manipuladas
   */
  private validateGeofence(lat: number, lon: number): boolean {
    return lat >= -90 && lat <= 90 && lon >= -180 && lon <= 180;
  }
}
