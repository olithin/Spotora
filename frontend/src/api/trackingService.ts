import client from './client';
import type { ApiResponse, CreateOutboundClickRequest } from '../types';

export const trackingService = {
  recordClick: (data: CreateOutboundClickRequest) =>
    client.post<ApiResponse<null>>('/outbound-clicks', data).then((r) => r.data),
};
