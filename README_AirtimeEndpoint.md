# Airtime Recharge Endpoint

## Overview
This endpoint handles airtime recharge requests by calling an external API and generating a random 10-digit reference number.

## Endpoint Details

**URL:** `POST /api/airtime/recharge`

**Request Body:**
```json
{
    "account": "211/111111/1/2548/3",
    "amount": "100",
    "type": "A",
    "phone": "0784123456"
}
```

**Success Response (200 OK):**
```json
{
    "status": "200",
    "reference": "1428547263",
    "message": "SUCCESS"
}
```

**Failure Response (409 Conflict):**
```json
{
    "status": "409",
    "message": "FAILED"
}
```

## Features

1. **Automatic Reference Generation**: The endpoint automatically generates a random 10-digit reference number
2. **Fixed Type**: The `type` field is always set to "A" as required
3. **External API Integration**: Calls the external API at `http://airtime.purchase.api:2003/airtime/recharge`
4. **Success/Failure Logic**: 
   - **Success (Status "200")**: When external API returns a reference
   - **Failure (Status "409")**: When external API does not return a reference
5. **HTTP Status Codes**: 
   - **200 OK**: When external API returns a reference (success)
   - **409 Conflict**: When external API does not return a reference (failure)
   - **500 Internal Server Error**: For other errors
6. **Error Handling**: Proper error handling with meaningful error messages

## Usage Example

```bash
curl -X POST "https://your-api-domain/api/airtime/recharge" \
  -H "Content-Type: application/json" \
  -d '{
    "account": "211/111111/1/2548/3",
    "amount": "100",
    "type": "A",
    "phone": "0784123456"
  }'
```

## Implementation Details

- **Controller**: `AirtimeController` in `Controllers/AirtimeController.cs`
- **Service**: `AirtimeService` in `Services/AirtimeService.cs`
- **Models**: 
  - `AirtimeRechargeInput` in `Models/AirtimeRechargeInput.cs`
  - `AirtimeRechargeResponse` in `Models/AirtimeRechargeResponse.cs`
- **Configuration**: `AirtimeConfig` in `Configuration/AirtimeConfig.cs`

## Configuration

The endpoint configuration is stored in `appsettings.json`:

```json
{
  "Dependencies": {
    "Services": {
      "Airtime": {
        "BaseUrl": "http://airtime.purchase.api:2003",
        "RechargeEndpoint": "/airtime/recharge"
      }
    }
  }
}
```

## External API Details

**External API Endpoint:** `http://airtime.purchase.api:2003/airtime/recharge`

**External API Request Body:**
```json
{
    "account": "211/111111/1/2548/3",
    "amount": "100",
    "reference": "1754321412",
    "type": "A",
    "phone": "0784123456"
}
```

**External API Response:**
```json
{
    "status": "00",
    "reference": "1754321412",
    "message": "ACK"
}
```

## Dependencies

The service is registered in the dependency injection container in `Program.cs` and uses a named HttpClient for making external API calls. The configuration is injected using `IOptions<AirtimeConfig>`. 