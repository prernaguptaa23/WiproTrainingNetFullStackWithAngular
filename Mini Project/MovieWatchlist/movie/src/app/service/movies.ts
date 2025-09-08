import { Injectable } from '@angular/core';
import { Observable, of, throwError } from 'rxjs';
import { delay } from 'rxjs/operators';
import { MovieModel } from '../models/movie';
@Injectable({
  providedIn: 'root'
})
export class MovieService {
  private movies: MovieModel[] = [];

  constructor() {
    // Load movies from LocalStorage or use default if nothing saved
    const saved = localStorage.getItem('movies');
    this.movies = saved ? JSON.parse(saved) : [
      { id: 1, title: 'Inception', year: 2010, watched: true, rating: 9, appWatchHighlight: false },
      { id: 2, title: 'The Matrix', year: 1999, watched: false, rating: undefined, appWatchHighlight: false },
    ];
  }

  private saveToStorage() {
    localStorage.setItem('movies', JSON.stringify(this.movies));
  }

  getMovies(): Observable<MovieModel[]> {
    // Simulate random error sometimes for retry demo
    if (Math.random() < 0.3) {
      return throwError(() => new Error('Random API failure')).pipe(delay(500));
    }
    return of(this.movies).pipe(delay(500));
  }

  addMovie(movie: MovieModel): Observable<MovieModel> {
    movie.id = this.movies.length + 1;
    this.movies.push(movie);
    return of(movie).pipe(delay(300));
  }

  updateMovie(movie: MovieModel): Observable<MovieModel> {
    const index = this.movies.findIndex(m => m.id === movie.id);
    if (index > -1) this.movies[index] = movie;
    return of(movie).pipe(delay(300));
  }

  deleteMovie(id: number): Observable<boolean> {
    this.movies = this.movies.filter(m => m.id !== id);
    return of(true).pipe(delay(300));
  }
}
