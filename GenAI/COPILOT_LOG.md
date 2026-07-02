# GitHub Copilot Usage Log

## Entry 1

**Task:** Creating the Shipment Repository methods.

**Copilot Suggestion:** Generated the basic ADO.NET code to execute stored procedures using `SqlConnection`, `SqlCommand`, and `SqlDataReader`.

**Decision:** ACCEPTED

**Reason:** The generated code followed ADO.NET best practices and required only minor formatting changes.

---

## Entry 2

**Task:** Implementing custom exception handling in the repository layer.

**Copilot Suggestion:** Suggested catching a generic `Exception` for all database operations.

**Decision:** MODIFIED

**Reason:** Instead of catching only `Exception`, the code was changed to catch specific exceptions such as `SqlException`, `InvalidOperationException`, and custom repository exceptions. This provides better error handling and more meaningful error messages.

---

## Entry 3

**Task:** Creating the ASP.NET Core API controller.

**Copilot Suggestion:** Generated CRUD endpoints for the ShipmentController.

**Decision:** ACCEPTED

**Reason:** The generated controller structure matched the project architecture and required only endpoint adjustments.

---

## Entry 4

**Task:** Writing the Python analytics report.

**Copilot Suggestion:** Suggested using `shipment["weight"]` to calculate average weight.

**Decision:** MODIFIED

**Reason:** The actual API returned the property `weightKg`. The code was updated to use `shipment["weightKg"]` to avoid runtime errors and correctly calculate shipment weights.

---

## Entry 5

**Task:** Writing SQL queries for shipment reporting.

**Copilot Suggestion:** Suggested using `SELECT *` in the query.

**Decision:** REJECTED

**Reason:** Explicitly selecting only the required columns improves readability, reduces unnecessary data retrieval, and follows SQL best practices.
