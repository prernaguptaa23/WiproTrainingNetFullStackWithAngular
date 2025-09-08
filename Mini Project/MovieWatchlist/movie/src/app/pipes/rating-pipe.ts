import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'ratingStars',
  standalone: true
})
export class RatingPipe implements PipeTransform {
  transform(value?: number): string {
    if (!value) return 'No rating';
    return '⭐'.repeat(value) + ` (${value}/10)`;
  }
}
