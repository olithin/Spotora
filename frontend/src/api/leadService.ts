import client from './client';
import type {
  ApiResponse,
  CreateLeadRequest,
  CreateContactRevealRequest,
  CreateReservationRequest,
  LeadRequestDto,
  ContactRevealDto,
  ReservationRequestDto,
} from '../types';

export const leadService = {
  createLead: (data: CreateLeadRequest) =>
    client.post<ApiResponse<LeadRequestDto>>('/leads', data).then((r) => r.data),

  createContactReveal: (data: CreateContactRevealRequest) =>
    client
      .post<ApiResponse<ContactRevealDto>>('/contact-reveals', data)
      .then((r) => r.data),

  createReservation: (data: CreateReservationRequest) =>
    client
      .post<ApiResponse<ReservationRequestDto>>('/reservation-requests', data)
      .then((r) => r.data),
};
