import { Module } from '@nestjs/common';
import { TypeOrmModule } from '@nestjs/typeorm';
import { ConfigModule } from '@nestjs/config';
import { Runner } from './runners/runner.entity';
import { Checkpoint } from './checkpoints/checkpoint.entity';
import { RunnersModule } from './runners/runners.module';
import { CheckpointsModule } from './checkpoints/checkpoints.module';
import { TrackingGateway } from './tracking/tracking.gateway';
import { RedisService } from './redis/redis.service';
import { LeaderboardController } from './leaderboard/leaderboard.controller';
import { VisualizationController } from './visualization/visualization.controller';

@Module({
  imports: [
    ConfigModule.forRoot({ isGlobal: true }),
    TypeOrmModule.forRoot({
      type: 'postgres',
      host: process.env.DB_HOST || 'localhost',
      port: Number(process.env.DB_PORT) || 5432,
      username: process.env.DB_USER || 'admin',
      password: process.env.DB_PASSWORD || 'password123',
      database: process.env.DB_NAME || 'marathon_db',
      entities: [Runner, Checkpoint],
      synchronize: true, // Sincronización automática de esquemas para desarrollo
    }),
    RunnersModule,
    CheckpointsModule,
  ],
  controllers: [LeaderboardController, VisualizationController],
  providers: [TrackingGateway, RedisService],
})
export class AppModule {}
