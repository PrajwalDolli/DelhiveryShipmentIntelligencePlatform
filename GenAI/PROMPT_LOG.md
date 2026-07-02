# Prompt Engineering Log

## Task

Write an SQL query to find all shipments that have been In Transit for more than 3 days.

---

## Iteration 1

### Prompt

Write an SQL query to find all shipments that have been In Transit for more than 3 days.

### AI Output

```sql
SELECT *
FROM Shipments
WHERE Status = 'In Transit'
AND DATEDIFF(DAY, BookedAt, GETDATE()) > 3;
```

---

## Iteration 2

### Prompt

Write an optimized SQL Server query to retrieve only the shipment ID, AWB number, origin, destination, booked date, and status for shipments that have remained in the 'In Transit' status for more than 3 days. Use SQL Server syntax and avoid using SELECT *.

### AI Output

```sql
SELECT
    ShipmentId,
    AWBNumber,
    Origin,
    Destination,
    BookedAt,
    Status
FROM Shipments
WHERE Status = 'In Transit'
  AND DATEDIFF(DAY, BookedAt, GETDATE()) > 3;
```

---

## Reflection

The second prompt was more specific by defining the required database platform, selecting only the necessary columns, and explicitly avoiding `SELECT *`. This produced a cleaner, more efficient, and production-ready SQL query.
