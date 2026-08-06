import { Module } from '@nestjs/common';
import { TypeOrmModule } from '@nestjs/typeorm';
import { Checkpoint } from './checkpoint.entity';

@Module({
  imports: [TypeOrmModule.forFeature([Checkpoint])],
})
export class CheckpointsModule {}
