export interface CreateLeadRequest {
  localProductListingId: string;
  contactMethod: string;
  notes: string | null;
}

export interface CreateContactRevealRequest {
  localProductListingId: string;
  revealType: string;
}

export interface CreateReservationRequest {
  localProductListingId: string;
  requestedDate: string;
  requestedQuantity: number;
  notes: string | null;
}

export interface LeadRequestDto {
  id: string;
  status: string;
  createdAt: string;
}

export interface ContactRevealDto {
  id: string;
  status: string;
  createdAt: string;
}

export interface ReservationRequestDto {
  id: string;
  status: string;
  requestedDate: string;
  requestedQuantity: number;
  createdAt: string;
}
