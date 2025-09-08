import { Component, OnInit } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { MovieModel } from './models/movie';
import { MovieService } from './service/movies';
import { retry } from 'rxjs';
import { MovieListComponent } from "./components/movie-list/movie-list";
import { CommonModule } from '@angular/common';
import { MovieFormComponent } from "./components/movie-form/movie-form";
@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrls: ['./app.scss'],
  standalone:true,
  imports: [FormsModule, MovieListComponent, CommonModule, MovieFormComponent]
})
export class AppComponent implements OnInit {
  movies: MovieModel[] = [];
  loading = false;
  error = '';
  selectedMovie: MovieModel | null = null;

  constructor(private movieService: MovieService) {}

  ngOnInit() {
    this.loadMovies();
  }

  loadMovies() {
    this.loading = true;
    this.error = '';
    this.movieService.getMovies()
      .pipe(
        retry(3), // retry 3 times on failure
      )
      .subscribe({
        next: (movies) => {
          this.movies = movies;
          this.loading = false;
        },
        error: (err) => {
          this.error = err.message || 'Failed to load movies';
          this.loading = false;
        }
      });
  }

 onSubmit(movie: MovieModel) {
  if (this.selectedMovie) {
    this.movieService.updateMovie(movie).subscribe(() => {
      this.loadMovies();
      this.selectedMovie = null;
    });
  } else {
    this.movieService.addMovie(movie).subscribe(() => this.loadMovies());
  }
}

onEdit(movie: MovieModel) {
  this.selectedMovie = { ...movie };
}

onDelete(id: number) {
  if (confirm('Are you sure you want to delete this movie?')) {
    this.movieService.deleteMovie(id).subscribe(() => this.loadMovies());
  }
}

toggleWatched(movie: MovieModel) {
  const updatedMovie = { ...movie, watched: !movie.watched };
  this.movieService.updateMovie(updatedMovie).subscribe(() => this.loadMovies());
}

onCancel() {
  this.selectedMovie = null;
}
}
