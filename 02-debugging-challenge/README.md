
# Task 2 — Debugging Challenge Solution

## Objective

Investigate why the checkout E2E test fails intermittently in CI while passing locally.

---

# Root Cause Analysis

## 1. Timeout Issue During Discount Processing

The test waits only 3 seconds for the discount confirmation:

```csharp
await Page.Locator(".discount-applied").WaitForAsync(new LocatorWaitForOptions
{
    Timeout = 3000
});
```

This timeout is too aggressive for the staging environment.

CI logs show backend services frequently exceed 3 seconds.

The network logs confirm:
- pricing-service degradation
- request timeouts
- pending API calls

This means:
- backend processing has not completed
- UI is still loading
- test fails before completion

---

# 2. Backend Service Degradation

Observed issues:
- pricing-service response time > 3000ms
- queue buildup
- degraded service status
- retry recommendations from health API

Therefore the issue is not purely test-related.

---

# 3. Incorrect Price Assertion Logic

Current implementation:
```csharp
var expectedPrice = originalPrice * 0.8;
```

Example:
4999 * 0.8 = 3999.2

Actual UI values:
- 3999.0
- 4000.0

This indicates:
- rounding logic on backend
- formatting differences
- strict equality failure

---

# 4. Floating Point Precision Problem

The test uses:
```csharp
double.Parse()
```

Currency calculations should use:
```csharp
decimal
```

---

# 5. Weak Synchronization Strategy

The current implementation waits only for:
```csharp
.discount-applied
```

instead of:
- API completion
- network stabilization
- pricing calculation completion

This creates race conditions.

---

# Recommended Fixes

## Fix 1 — Increase Timeout Reliability

Replace:
```csharp
await Page.Locator(".discount-applied").WaitForAsync(new LocatorWaitForOptions
{
    Timeout = 3000
});
```

With:
```csharp
await Expect(Page.Locator(".discount-applied"))
    .ToBeVisibleAsync(new()
    {
        Timeout = 10000
    });
```

---

## Fix 2 — Wait for Pricing API Completion

```csharp
await Page.RunAndWaitForResponseAsync(
    async () =>
    {
        await applyBtn.ClickAsync();
    },
    response =>
        response.Url.Contains("/pricing/calculate") &&
        response.Status == 200
);
```

---

## Fix 3 — Use Decimal for Currency

Replace:
```csharp
double.Parse()
```

with:
```csharp
decimal.Parse()
```

---

## Fix 4 — Handle Rounding Correctly

Replace:
```csharp
Assert.AreEqual(expectedPrice, finalPrice);
```

With:
```csharp
Assert.That(finalPrice,
    Is.EqualTo(expectedPrice).Within(1));
```

OR:

```csharp
var expectedPrice = Math.Round(originalPrice * 0.8m, 0);
```

depending on business rules.

---

# Final Conclusion

The failures are caused by BOTH:

1. Test instability
- aggressive timeout
- weak synchronization
- floating-point assertion issues

2. Backend/service instability
- pricing-service degradation
- slow API response times
- staging latency

The issue is not solely caused by the test implementation.
