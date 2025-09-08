import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { AppComponent } from './app';
import { RatingPipe } from './pipes/rating-pipe';
import { WatchedHighlightDirective } from './directives/watched-highlight';
import { CommonModule } from '@angular/common';

@NgModule({
  declarations: [
    
  ],
  imports: [
    AppComponent,
    FormsModule,
    RatingPipe,
    WatchedHighlightDirective,
    CommonModule
  ],
  providers: [],
  //bootstrap: [AppComponent]
})
export class AppModule { }
