import { Module } from '@nestjs/common';
import { TypeOrmModule } from '@nestjs/typeorm';
import { Runner } from './runner.entity';
import { RunnersController } from './runners.controller';
import { RunnersService } from './runners.service';
import { RedisService } from '../redis/redis.service';

@Module({
  imports: [TypeOrmModule.forFeature([Runner])],
  controllers: [RunnersController],
  providers: [RunnersService, RedisService],
  exports: [RunnersService],
})
export class RunnersModule {}
