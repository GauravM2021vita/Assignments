import { Component, inject, OnInit } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { CategoryDto, UnitDto } from '../../core/models/category.models';
import { ConvertUnitResponse } from '../../core/models/conversion.models';
import { ProblemDetails } from '../../core/models/api-error.models';
import { CategoryService } from '../../core/services/category.service';
import { ConversionService } from '../../core/services/conversion.service';

@Component({
  selector: 'app-converter',
  imports: [ReactiveFormsModule],
  templateUrl: './converter.component.html',
  styleUrl: './converter.component.scss'
})
export class ConverterComponent implements OnInit {
  private readonly formBuilder = inject(NonNullableFormBuilder);
  private readonly categoryService = inject(CategoryService);
  private readonly conversionService = inject(ConversionService);

  readonly form = this.formBuilder.group({
    category: ['', [Validators.required]],
    fromUnit: ['', [Validators.required]],
    toUnit: ['', [Validators.required]],
    value: [0, [Validators.required, Validators.min(-1_000_000_000), Validators.max(1_000_000_000)]]
  });

  categories: CategoryDto[] = [];
  units: UnitDto[] = [];
  result: ConvertUnitResponse | null = null;
  errorMessage = '';
  isLoadingCategories = false;
  isLoadingUnits = false;
  isConverting = false;

  ngOnInit(): void {
    this.loadCategories();

    this.form.controls.category.valueChanges.subscribe((category) => {
      this.result = null;
      this.units = [];
      this.form.controls.fromUnit.reset('');
      this.form.controls.toUnit.reset('');

      if (category) {
        this.loadUnits(category);
      }
    });
  }

  convert(): void {
    this.errorMessage = '';
    this.result = null;

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const request = this.form.getRawValue();
    if (request.fromUnit === request.toUnit) {
      this.errorMessage = 'Choose two different units.';
      return;
    }

    this.isConverting = true;
    this.conversionService
      .convert(request)
      .pipe(finalize(() => (this.isConverting = false)))
      .subscribe({
        next: (response) => {
          this.result = response;
        },
        error: (error: unknown) => {
          this.errorMessage = this.describeError(error);
        }
      });
  }

  private loadCategories(): void {
    this.isLoadingCategories = true;
    this.categoryService
      .getCategories()
      .pipe(finalize(() => (this.isLoadingCategories = false)))
      .subscribe({
        next: (categories) => {
          this.categories = categories;
          if (categories.length > 0) {
            this.form.controls.category.setValue(categories[0].slug);
          }
        },
        error: (error: unknown) => {
          this.errorMessage = this.describeError(error);
        }
      });
  }

  private loadUnits(category: string): void {
    this.isLoadingUnits = true;
    this.categoryService
      .getUnits(category)
      .pipe(finalize(() => (this.isLoadingUnits = false)))
      .subscribe({
        next: (units) => {
          this.units = units;
        },
        error: (error: unknown) => {
          this.errorMessage = this.describeError(error);
        }
      });
  }

  private describeError(error: unknown): string {
    if (!(error instanceof HttpErrorResponse)) {
      return 'Something went wrong. Try again.';
    }

    if (error.status === 0) {
      return 'Cannot reach the API. Confirm the backend is running.';
    }

    const problem = error.error as ProblemDetails | undefined;
    const validationMessages = problem?.errors
      ? Object.values(problem.errors).flat()
      : [];

    if (validationMessages.length > 0) {
      return validationMessages.join(' ');
    }

    return problem?.detail ?? problem?.title ?? 'The API returned an error.';
  }
}

