import { bootstrapApplication } from '@angular/platform-browser';
import { AppComponent } from './app/app';
import { importProvidersFrom } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import 'zone.js';

bootstrapApplication(AppComponent, {
  providers: [
    importProvidersFrom(FormsModule, CommonModule)
  ]
}).catch(err => console.error(err));
