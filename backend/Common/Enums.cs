namespace LocalFlow.Api.Common;

public enum UserRole { Visitor = 0, BusinessOwner = 1, Admin = 2 }

public enum StayType { Hotel = 0, Apartment = 1, Villa = 2, Hostel = 3, Guesthouse = 4 }

public enum PriceLevel { Budget = 0, Moderate = 1, Premium = 2, Luxury = 3 }

public enum SellerType { VerifiedBusiness = 0, LocalSeller = 1, CommunityRecommendation = 2 }

public enum MonetizationType { None = 0, Affiliate = 1, LeadGen = 2, Sponsored = 3, Subscription = 4 }

public enum PublicLocationLevel { Hidden = 0, Approximate = 1, Exact = 2 }

public enum LeadStatus { New = 0, Contacted = 1, Closed = 2, Expired = 3 }

public enum ContactRevealStatus { Pending = 0, Revealed = 1, Denied = 2 }

public enum ReservationStatus { Pending = 0, Confirmed = 1, Rejected = 2, Cancelled = 3 }

public enum ClickType { AffiliateLink = 0, BookingLink = 1, PhoneReveal = 2, WhatsAppClick = 3, ExternalLink = 4 }

public enum LinkType { Booking = 0, Affiliate = 1, Social = 2, Website = 3 }

public enum SuggestionStatus { New = 0, Reviewed = 1, Approved = 2, Rejected = 3 }
