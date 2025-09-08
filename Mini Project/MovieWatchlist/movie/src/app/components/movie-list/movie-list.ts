import { Component, EventEmitter, Input, Output } from '@angular/core';
import { MovieModel } from '../../models/movie';
import { RatingPipe } from '../../pipes/rating-pipe';
import { FormsModule } from '@angular/forms';
import { CommonModule , NgIf } from '@angular/common';
import { WatchedHighlightDirective } from '../../directives/watched-highlight';
@Component({
  selector: 'app-movie-list',
  templateUrl: './movie-list.html',
  standalone: true,
  imports: [RatingPipe, FormsModule, CommonModule, NgIf, WatchedHighlightDirective]
})
export class MovieListComponent {
  @Input() movies: MovieModel[] = [];
  @Output() edit = new EventEmitter<MovieModel>();
  @Output() delete = new EventEmitter<number>();
  @Output() toggleWatched = new EventEmitter<MovieModel>();
}
