export interface MovieModel {
appWatchHighlight: any;
  id: number;
  title: string;
  year: number;
  watched: boolean;
  rating?: number; // optional rating 1-10
}
