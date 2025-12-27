import { HttpClient } from '@angular/common/http';
import { Component, effect, inject, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('Dating App');
  times = 0
  private _httpClient = inject(HttpClient);
  members = signal<any[]>([]);

  constructor() {
    effect(() => {
      this.times++
      console.log("Effect running...", this.times, this.title())
      this._httpClient.get('https://localhost:5002/api/members').subscribe({
        next: users => {
          this.members.set(users as any[]);
          console.log('Fetched users:', this.members());
        },
        error: err => console.error(err),
        complete: () => console.log('Completed HTTP request')
      })
    }
    )
  }
}
