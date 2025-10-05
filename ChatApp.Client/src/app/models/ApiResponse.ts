export interface ApiResponse<T = any> {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  data: T;
}
