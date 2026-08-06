import { Entity, Column, PrimaryGeneratedColumn, Index } from 'typeorm';

export enum RunnerStatus {
  REGISTERED = 'registered',
  RUNNING = 'running',
  FINISHED = 'finished',
  DNF = 'dnf',
}

@Entity('runners')
export class Runner {
  @PrimaryGeneratedColumn('uuid')
  id: string;

  @Index({ unique: true })
  @Column({ type: 'varchar', unique: true })
  bib_number: string;

  @Column({ type: 'varchar' })
  full_name: string;

  @Column({ type: 'varchar' })
  category: string;

  @Column({ type: 'varchar', length: 3 })
  country_code: string;

  @Column({
    type: 'enum',
    enum: RunnerStatus,
    default: RunnerStatus.REGISTERED,
  })
  status: RunnerStatus;
}
