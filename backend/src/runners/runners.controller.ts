import { Controller, Get, Post, Body, Param } from '@nestjs/common';
import { RunnersService } from './runners.service';
import { Runner } from './runner.entity';

@Controller('runners')
export class RunnersController {
  constructor(private readonly runnersService: RunnersService) {}

  @Get()
  findAll(): Promise<Runner[]> {
    return this.runnersService.findAll();
  }

  @Get(':id')
  findOne(@Param('id') id: string): Promise<Runner> {
    return this.runnersService.findOne(id);
  }

  @Post()
  create(@Body() runner: Partial<Runner>): Promise<Runner> {
    return this.runnersService.create(runner);
  }
}
