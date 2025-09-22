# Shopping Cart API

## Introduction

This project implements a simple e-commerce shopping cart API in C#/.NET Core based on an original Java snippet.

**Objectives:** Improve code readability, maintainability, and correctness, while applying **SOLID principles** and preserving the original business functionality.

The API allows users to:

* Add items to a cart and get the current total.
* Handle invalid input gracefully.
* Log Events using ILogger

---

## Approach

* Converted Java snippet to C#/.NET Core, Find JavaToC#ConvertedCode NB: This is the code I used to make refactors.
* Applied **SOLID principles**:

  * Controllers handle HTTP requests; services handle business logic.
  * Models enforce domain rules; interfaces allow extensibility.
* `AddItem` automatically adds items and calculates totals; no separate `getTotal` endpoint needed.
* Centralized exception handling using middleware.
* Used ILogger for logging messages.

---

## API Endpoint

### Add Item to Cart

```
POST /shop/addItem
Content-Type: application/json
```

**Request Body**

```json
{
  "cartId": 1,
  "itemName": "Widget",
  "price": 10.00,
  "quantity": 2
}
```

**Response**

```json
{
  "cartId": 1,
  "total": 20,
  "items": [
    { "itemName": "Widget", "price": 10, "quantity": 2 }
  ]
}
```

> **Note:** `getTotal` endpoint was removed because totals are derived from the cart ,This ensures up-to-date totals without requiring a separate call, reducing redundant endpoints and keeping the API simple and consistent

---

## Models

### CartItem

* Represents a single item in the cart.
* Validates item name, price, and quantity.
* Includes method to safely add quantity.

### Cart

* Contains a list of `CartItem` objects.
* Handles merging duplicate items.

### AddItemRequest

* Request model for adding items.
* Validated using FluentValidation or `[Required]` / `[Range]`.

---

## Libraries / Technologies Used

* **ASP.NET Core Web API** – HTTP endpoints.
* **FluentValidation** – request validation.
* **ILogger** – logs key cart events.
* **System.Linq** – sums totals.
* **Global Exception Middleware** – centralized exception handling.

---

## Design Considerations

* Single `AddItem` endpoint ensures consistent totals without redundant calls.
* Added IShoppingCartService + ICartTotalCalculator 
* SOLID principles maintain clean separation of concerns.
* Domain-driven design keeps business rules encapsulated in models.

