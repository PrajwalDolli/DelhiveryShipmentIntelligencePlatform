// JavaScript source code
const apiUrl = "https://localhost:5218/api/shipments";


// =============================================
// DSIP Tracking Dashboard
// app.js
// =============================================

// API Base URL
// Replace the port number with your API port.
const apiUrl = "https://localhost:5218/api/shipments";


// =============================================
// Document Ready
// =============================================

$(document).ready(function () {

    // Load all shipments when page opens
    loadShipments();

    // Load dashboard statistics
    loadStats();

});


// =============================================
// Loading Indicator
// =============================================

function showLoading() {

    $("#loading").show();

}

function hideLoading() {

    $("#loading").hide();

}


// =============================================
// Notification
// =============================================

function showNotification(message, isSuccess = true) {

    $("#notification")
        .removeClass("success error")
        .addClass(isSuccess ? "success" : "error")
        .text(message)
        .fadeIn();

    setTimeout(function () {

        $("#notification").fadeOut();

    }, 3000);

}


// =============================================
// Load Shipments
// =============================================

function loadShipments() {

    showLoading();

    $.ajax({

        url: apiUrl,

        type: "GET",

        success: function (response) {

            renderShipmentTable(response);

            hideLoading();

        },

        error: function () {

            hideLoading();

            showNotification("Unable to load shipments.", false);

        }

    });

}


// =============================================
// Load Statistics
// =============================================

function loadStats() {

    showLoading();

    $.ajax({

        url: apiUrl + "/stats",

        type: "GET",

        success: function (response) {

            $("#bookedCount").text(response.booked);

            $("#inTransitCount").text(response.inTransit);

            $("#outForDeliveryCount").text(response.outForDelivery);

            $("#deliveredCount").text(response.delivered);

            $("#rtoCount").text(response.rto);

            hideLoading();

        },

        error: function () {

            hideLoading();

            showNotification("Unable to load statistics.", false);

        }

    });

}

// =============================================
// Display Shipments in Table
// =============================================

function renderShipmentTable(shipments) {

    // Get table body
    let tableBody = $("#shipmentTable tbody");

    // Remove old rows
    tableBody.empty();

    // Loop through each shipment
    $.each(shipments, function (index, shipment) {

        // Create status dropdown
        let statusDropdown = `
            <select class="statusDropdown" data-awb="${shipment.awbNumber}">
                <option value="Booked" ${shipment.status === "Booked" ? "selected" : ""}>Booked</option>
                <option value="In Transit" ${shipment.status === "In Transit" ? "selected" : ""}>In Transit</option>
                <option value="Out for Delivery" ${shipment.status === "Out for Delivery" ? "selected" : ""}>Out for Delivery</option>
                <option value="Delivered" ${shipment.status === "Delivered" ? "selected" : ""}>Delivered</option>
                <option value="RTO" ${shipment.status === "RTO" ? "selected" : ""}>RTO</option>
            </select>
        `;

        // Create delete button
        let deleteButton = `
            <button class="deleteBtn" data-id="${shipment.shipmentId}">
                Delete
            </button>
        `;

        // Create table row
        let row = `
            <tr>

                <td>${shipment.awbNumber}</td>

                <td>${shipment.senderName}</td>

                <td>${shipment.receiverName}</td>

                <td>${shipment.origin} → ${shipment.destination}</td>

                <td>${shipment.weightKg}</td>

                <td>${statusDropdown}</td>

                <td>${deleteButton}</td>

            </tr>
        `;

        tableBody.append(row);

    });

}