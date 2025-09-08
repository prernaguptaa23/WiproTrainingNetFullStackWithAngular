import { Component, signal } from '@angular/core';
import { Store } from '@ngrx/store';
@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  standalone: false,
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('testingapp');
  constructor(store: Store<{counter: number}>){
      store.select('counter').subscribe(count => {
        console.log()
    });
  }
  increment() {

  }

  decrement() {

  }

  reset() {

  }
}
