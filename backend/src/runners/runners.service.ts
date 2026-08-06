import { Injectable, NotFoundException } from '@nestjs/common';
import { InjectRepository } from '@nestjs/typeorm';
import { Repository } from 'typeorm';
import { Runner } from './runner.entity';
import { RedisService } from '../redis/redis.service';

@Injectable()
export class RunnersService {
  constructor(
    @InjectRepository(Runner)
    private runnersRepository: Repository<Runner>,
    private redisService: RedisService,
  ) {}

  async findAll(): Promise<Runner[]> {
    return this.runnersRepository.find();
  }

  async findOne(id: string): Promise<Runner> {
    const runner = await this.runnersRepository.findOne({ where: { id } });
    if (!runner) throw new NotFoundException(`Corredor con ID ${id} no encontrado`);
    return runner;
  }

  async create(runnerDto: Partial<Runner>): Promise<Runner> {
    const newRunner = this.runnersRepository.create(runnerDto);
    const saved = await this.runnersRepository.save(newRunner);
    
    // Actualizar caché de detalle en Redis
    await this.redisService.setRunnerDetail(saved.id, {
      bib: saved.bib_number,
      name: saved.full_name,
      category: saved.category,
      country: saved.country_code,
      status: saved.status,
    });

    return saved;
  }
}
