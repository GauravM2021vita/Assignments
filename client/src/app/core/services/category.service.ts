import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CategoryDto, UnitDto } from '../models/category.models';

@Injectable({ providedIn: 'root' })
export class CategoryService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = environment.apiBaseUrl;

  getCategories(): Observable<CategoryDto[]> {
    return this.http.get<CategoryDto[]>(`${this.apiBaseUrl}/categories`);
  }

  getUnits(category: string): Observable<UnitDto[]> {
    return this.http.get<UnitDto[]>(`${this.apiBaseUrl}/categories/${encodeURIComponent(category)}/units`);
  }
}

