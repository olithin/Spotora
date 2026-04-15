export interface ApiEnvelope<T = unknown> {
  success: boolean;
  data?: T;
  message?: string | null;
  errors?: string[] | null;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  hasMore: boolean;
}
