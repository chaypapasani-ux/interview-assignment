
# Task 3 — Full Stack Integration Testing

## Implemented Components

### API Client
Implemented:
- CreatePromotionAsync
- GetPromotionAsync
- DeletePromotionAsync
- ResetAsync

### Database Helper
Implemented:
- PostgreSQL connection
- Order retrieval
- Audit log verification
- Cleanup methods
- Order total validation

### Checkout Page Object
Implemented:
- Navigation
- Promo code application
- Price extraction
- Discount verification
- Error validation
- Order placement

### Integration Tests
Implemented:
- Happy path flow
- Invalid promo validation
- Expired promo validation
- Wrong category validation

## Improvements

- Explicit waits used
- No Thread.Sleep
- Idempotent tests
- Dynamic promo codes
- Proper cleanup
- Page Object Model structure
- API → UI → Database validation flow
