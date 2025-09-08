import { Directive, ElementRef, Input, OnChanges, Renderer2, SimpleChanges } from '@angular/core';

@Directive({
  selector: '[appWatchedHighlight]',
  standalone:true
})
export class WatchedHighlightDirective implements OnChanges {
  @Input() appWatchedHighlight: boolean = false;

  constructor(private el: ElementRef, private renderer: Renderer2) {}

  ngOnChanges(changes: SimpleChanges) {
    if (this.appWatchedHighlight) {
      this.renderer.setStyle(this.el.nativeElement, 'background-color', '#d4edda'); // light green
    } else {
      this.renderer.removeStyle(this.el.nativeElement, 'background-color');
    }
  }
}
