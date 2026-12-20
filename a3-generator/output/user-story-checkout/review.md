# Customer can check out with items in the cart

## Coverage

| AC | Text | Status | Evidence |
|---|---|---|---|
| AC-1 | A shopper can add a product to the cart and sees the cart badge show the item count. | full | Cart_AddItem_ShowsBadgeAndRow |
| AC-2 | A shopper can complete checkout with first name, last name and postal code and sees a thank-you message. | partial | Workflow_Order_Checkout_Happy_Path (JSON spec, not checked for the thank-you message by a named test) |
| AC-3 | Checkout shows an error when the first name is missing. | full | Checkout_Missing_FirstName_ShowsError |
| AC-4 | The order summary shows the item subtotal for the products in the cart. | none |  |

## Test cases

### TC-1 Complete checkout shows thank-you message
Type: Positive | Priority: 1 | Lane: ui | ACs: AC-2

1. Log in as a valid user  
   Expected: The products page opens
2. Add the backpack to the cart and open the cart  
   Expected: The cart lists one item
3. Click Checkout and enter first name, last name and postal code, then Continue  
   Expected: The order summary opens
4. Click Finish  
   Expected: The thank-you message 'Thank you for your order' is shown

### TC-2 Order summary shows item subtotal
Type: Positive | Priority: 2 | Lane: ui | ACs: AC-4

1. Log in as a valid user  
   Expected: The products page opens
2. Add the backpack to the cart and open the cart  
   Expected: The cart lists one item
3. Click Checkout and enter valid customer details, then Continue  
   Expected: The order summary opens
4. Read the item total on the summary  
   Expected: The item total shows the price of the backpack, 29.99

### TC-3 Checkout shows error when last name is missing
Type: Negative | Priority: 2 | Lane: ui | ACs: AC-2

1. Log in as a valid user  
   Expected: The products page opens
2. Add the backpack to the cart and open the cart  
   Expected: The cart lists one item
3. Click Checkout, enter first name and postal code only, then Continue  
   Expected: Checkout stays on the form
4. Read the error message  
   Expected: The message says Last Name is required

### TC-4 Checkout shows error when postal code is missing
Type: Negative | Priority: 3 | Lane: ui | ACs: AC-2

1. Log in as a valid user  
   Expected: The products page opens
2. Add the backpack to the cart and open the cart  
   Expected: The cart lists one item
3. Click Checkout, enter first and last name only, then Continue  
   Expected: Checkout stays on the form
4. Read the error message  
   Expected: The message says Postal Code is required

## Validation

- No errors
- warning: AC-1 has no generated test (check coverage report: it may already be covered)
- warning: AC-3 has no generated test (check coverage report: it may already be covered)
