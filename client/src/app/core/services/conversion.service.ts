import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ConvertUnitRequest, ConvertUnitResponse } from '../models/conversion.models';

@Injectable({ providedIn: 'root' })
export class ConversionService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = environment.apiBaseUrl;

  convert(request: ConvertUnitRequest): Observable<ConvertUnitResponse> {
    return this.http.post<ConvertUnitResponse>(`${this.apiBaseUrl}/conversions/convert`, request);
  }
}

