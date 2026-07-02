import requests
import pandas as pd
import argparse
import csv
import sys

from collections import Counter
from datetime import datetime

# ==========================
# API Configuration
# ==========================
API_BASE_URL = "http://localhost:5218/api/shipments"


# ==========================
# Fetch All Shipments
# ==========================
def fetch_shipments():
    try:
        response = requests.get(API_BASE_URL)
        response.raise_for_status()
        return response.json()

    except requests.exceptions.RequestException:
        print("ERROR: DSIP API is offline.")
        sys.exit(1)


# ==========================
# Fetch Shipment Statistics
# ==========================
def fetch_stats():
    try:
        response = requests.get(f"{API_BASE_URL}/stats")
        response.raise_for_status()
        return response.json()

    except requests.exceptions.RequestException:
        print("ERROR: DSIP API is offline.")
        sys.exit(1)



# ==========================
# Calculate Report Metrics
# ==========================
def calculate_metrics(shipments):

    total_shipments = len(shipments)

    # Count shipments by status
    status_counts = Counter(shipment["status"] for shipment in shipments)

    # Calculate average weight
    total_weight = sum(shipment["weightKg"] for shipment in shipments)

    average_weight = (
        total_weight / total_shipments
        if total_shipments > 0
        else 0
    )

    # Find heaviest shipment
    heaviest = max(shipments, key=lambda shipment: shipment["weightKg"])

    return {
        "total": total_shipments,
        "status_counts": status_counts,
        "average_weight": average_weight,
        "heaviest": heaviest
    }

# ==========================
# Print Report
# ==========================
def print_report(report):

    print("=" * 50)
    print("     DELHIVERY — END OF DAY SHIPMENT REPORT")
    print(f"     Date : {datetime.now().strftime('%Y-%m-%d')}")
    print("=" * 50)

    print(f"Total Shipments : {report['total']}")
    print()

    print(f"Booked           : {report['status_counts'].get('Booked', 0)}")
    print(f"In Transit       : {report['status_counts'].get('In Transit', 0)}")
    print(f"Out for Delivery : {report['status_counts'].get('Out for Delivery', 0)}")
    print(f"Delivered        : {report['status_counts'].get('Delivered', 0)}")
    print(f"RTO              : {report['status_counts'].get('RTO', 0)}")

    print("-" * 50)

    print(f"Avg Weight : {report['average_weight']:.2f} kg")

    print(
        f"Heaviest  : "
        f"{report['heaviest']['awbNumber']} "
        f"({report['heaviest']['weightKg']} kg)"
    )

    print("=" * 50)
# ==========================
# Export CSV
# ==========================
def export_csv(shipments):

    filename = f"Exports/delhivery_report_{datetime.now().strftime('%Y%m%d')}.csv"

    df = pd.DataFrame(shipments)

    df.to_csv(filename, index=False)

    print(f"\nCSV exported successfully: {filename}")

if __name__ == "__main__":

    parser = argparse.ArgumentParser()

    parser.add_argument(
        "--export",
        action="store_true",
        help="Export shipment report to CSV"
    )

    args = parser.parse_args()

    shipments = fetch_shipments()

    report = calculate_metrics(shipments)

    print_report(report)

    if args.export:
        export_csv(shipments)