import { Controller, Get } from '@nestjs/common';
import { RedisService } from '../redis/redis.service';

@Controller('visualization')
export class VisualizationController {
  constructor(private readonly redisService: RedisService) {}

  @Get('geojson')
  async getLiveGeoJson() {
    const livePositions = await this.redisService.getAllLivePositions();

    const features = livePositions.map((pos) => ({
      type: 'Feature',
      geometry: {
        type: 'Point',
        coordinates: [pos.longitude, pos.latitude],
      },
      properties: {
        runnerId: pos.runnerId,
      },
    }));

    return {
      type: 'FeatureCollection',
      features,
    };
  }
}
