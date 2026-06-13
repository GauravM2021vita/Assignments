export interface ConvertUnitRequest {
  category: string;
  fromUnit: string;
  toUnit: string;
  value: number;
}

export interface ConvertUnitResponse {
  category: string;
  fromUnit: string;
  toUnit: string;
  inputValue: number;
  convertedValue: number;
  targetSymbol: string;
}

