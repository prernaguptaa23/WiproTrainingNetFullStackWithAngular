import { Component, EventEmitter, Input, NgModule, Output } from '@angular/core';
import { NgForm } from '@angular/forms';
import { FormsModule } from '@angular/forms';
import { MovieModel } from '../../models/movie';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-movie-form',
  templateUrl: './movie-form.html',
  standalone: true,
  imports:[FormsModule, CommonModule]
})
export class MovieFormComponent {
  @Input() movie: MovieModel | null = null;
  @Output() submitMovie = new EventEmitter<MovieModel>();
  @Output() cancel = new EventEmitter<void>();

formMovie: MovieModel = { id: 0, title: '', year: 2025, watched: false, rating: undefined, appWatchHighlight: false };

ngOnChanges(): void {
  if (this.movie) {
    this.formMovie = { ...this.movie };
  } else {
    this.formMovie = { id: 0, title: '', year: 2025, watched: false, rating: undefined, appWatchHighlight: false };
  }
}

  ngOnInit() {
    this.formMovie = this.movie
      ? { ...this.movie }
      : { id: 0, title: '', year: new Date().getFullYear(), watched: false, rating: undefined, appWatchHighlight: false };
  }

  onSubmit(form: NgForm) {
    if (form.invalid) return;

    const movieData: MovieModel = {
      id: this.movie ? this.movie.id : 0,
      title: form.value.title,
      year: +form.value.year,
      watched: form.value.watched,
      rating: form.value.rating ? +form.value.rating : undefined,
      appWatchHighlight: false
    };

    this.submitMovie.emit(movieData);
    form.resetForm();
  }

  onCancel(form: NgForm) {
    form.resetForm();
    this.cancel.emit();
  }
}
