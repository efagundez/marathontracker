import { Entity, Column, PrimaryGeneratedColumn } from 'typeorm';

export enum CheckpointType {
  START = 'start',
  SPLIT = 'split',
  FINISH = 'finish',
}

@Entity('checkpoints')
export class Checkpoint {
  @PrimaryGeneratedColumn()
  id: number;

  @Column('decimal', { precision: 5, scale: 2 })
  km_mark: number;

  @Column('decimal', { precision: 9, scale: 6 })
  latitude: number;

  @Column('decimal', { precision: 9, scale: 6 })
  longitude: number;

  @Column({
    type: 'enum',
    enum: CheckpointType,
    default: CheckpointType.SPLIT,
  })
  type: CheckpointType;
}
