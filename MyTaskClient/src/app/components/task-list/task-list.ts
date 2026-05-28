import { Component, ChangeDetectorRef, PLATFORM_ID, Inject, Output, EventEmitter } from '@angular/core';
import { TaskDto } from '../../models/task.model';
import { TaskService } from '../../services/task';
import { CommonModule, isPlatformBrowser } from '@angular/common';
import { ScrollingModule } from '@angular/cdk/scrolling';
 
@Component({

  selector: 'app-task-list',

  imports: [CommonModule, ScrollingModule],

  templateUrl: './task-list.html',

  styleUrl: './task-list.scss',

})

export class TaskListComponent {

  tasks: TaskDto[] = [];

  serverTimeMs: number = 0;

  requestTimeMs: number = 0;

  renderTimeMs: number = 0;
 
  @Output() tasksLoaded = new EventEmitter<number>();
 
  private dataReceivedAt: number = 0;
 
  constructor(private taskService: TaskService, private cdr: ChangeDetectorRef, @Inject(PLATFORM_ID) private platformId: Object) { }
 
  ngOnInit() {

    const start = performance.now();
 
    this.taskService.getTasks().subscribe(data => {

      this.requestTimeMs = performance.now() - start;

      this.tasks = data.tasks;

      this.serverTimeMs = data.serverTimeMs;

      this.dataReceivedAt = performance.now();

      this.tasksLoaded.emit(this.tasks.length);

      this.cdr.detectChanges();
 
      if (isPlatformBrowser(this.platformId)) {

        requestAnimationFrame(() => {

          this.renderTimeMs = performance.now() - this.dataReceivedAt;

          this.cdr.detectChanges();

        });

      }

    });

  }
 
  getStatusClass(status: string): string {

    switch (status?.toLowerCase()) {

      case 'completed': return 'status-completed';

      case 'in progress': return 'status-in-progress';

      case 'pending': return 'status-pending';

      default: return 'status-default';

    }

  }
 
  getPriorityClass(priority: string): string {

    switch (priority?.toLowerCase()) {

      case 'high': return 'priority-high';

      case 'medium': return 'priority-medium';

      case 'low': return 'priority-low';

      default: return 'priority-default';

    }

  }

}