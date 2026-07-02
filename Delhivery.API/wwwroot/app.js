// ===========================================
// DSIP Tracking Dashboard
// app.js
// ===========================================

// API Base URL
// Since index.html is inside wwwroot, use a relative URL.
const apiUrl = "/api/shipments";

// Store all shipments for client-side filtering 
let allShipments = [];


// ===========================================
// Document Ready
// ===========================================

$(document).ready(function () {



    // Load shipments when page loads
    loadShipments();

    // Load statistics
    loadStats();

    // ===========================================
    // Book Shipment Form Submit
    // ===========================================

    $("#shipmentForm").submit(function (event) {

        // Prevent page refresh
        event.preventDefault();

        bookShipment();

    });

    $("#trackBtn").click(function () {

        trackShipment();

    });

    $(document).on("change", ".statusDropdown", function () {

        let awb = $(this).data("awb");

        let status = $(this).val();

        updateShipmentStatus(awb, status);

    });

    
$("#statusFilter").change(function () {

    filterShipments();

});


});


// ===========================================
// Loading Indicator
// ===========================================

function showLoading() {
    $("#loading").show();
}

function hideLoading() {
    $("#loading").hide();
}


// ===========================================
// Notification
// ===========================================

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


// ===========================================
// Load Shipments
// ===========================================

function loadShipments() {

    showLoading();

    $.ajax({

        url: apiUrl,

        type: "GET",

        success: function (response) {

           // renderShipmentTable(response);
            //Save shipments in memory
            allShipments = response;
            // Display all shipments 
            renderShipmentTable(allShipments);

            hideLoading();

        },

        error: function () {

            hideLoading();

            showNotification("Unable to load shipments.", false);

        }

    });

}


// ===========================================
// Load Statistics
// ===========================================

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

// ===========================================
// Render Shipment Table
// ===========================================

function renderShipmentTable(shipments) {

    // Get table body
    let tbody = $("#shipmentTable tbody");

    // Clear existing rows
    tbody.empty();

    // Loop through all shipments
    $.each(shipments, function (index, shipment) {

        let row = `
            <tr>

                <td>${shipment.awbNumber}</td>

                <td>${shipment.senderName}</td>

                <td>${shipment.receiverName}</td>

                <td>${shipment.origin} → ${shipment.destination}</td>

                <td>${shipment.weightKg}</td>

                <td>${shipment.status}</td><td>
    <select class="statusDropdown"
            data-awb="${shipment.awbNumber}">

        <option value="Booked"
            ${shipment.status === "Booked" ? "selected" : ""}>
            Booked
        </option>

        <option value="In Transit"
            ${shipment.status === "In Transit" ? "selected" : ""}>
            In Transit
        </option>

        <option value="Out for Delivery"
            ${shipment.status === "Out for Delivery" ? "selected" : ""}>
            Out for Delivery
        </option>

        <option value="Delivered"
            ${shipment.status === "Delivered" ? "selected" : ""}>
            Delivered
        </option>

        <option value="RTO"
            ${shipment.status === "RTO" ? "selected" : ""}>
            RTO
        </option>

    </select>
        <td> <button class="deleteBtn" onclick="deleteShipment(${shipment.shipmentId})"> Delete </button> </td>

            </tr>
        `;

        tbody.append(row);

    });

}


// ===========================================
// Book Shipment
// ===========================================

function bookShipment() {

    // Create DTO
    let shipment = {

        awbNumber: $("#awbNumber").val(),

        senderName: $("#senderName").val(),

        receiverName: $("#receiverName").val(),

        origin: $("#origin").val(),

        destination: $("#destination").val(),

        weightKg: parseFloat($("#weightKg").val())

    };

    showLoading();

    $.ajax({

        url: apiUrl,

        type: "POST",

        contentType: "application/json",

        data: JSON.stringify(shipment),

        success: function () {

            hideLoading();

            showNotification("Shipment booked successfully.");

            // Reload table
            loadShipments();

            // Reload statistics
            loadStats();

            // Clear form
            $("#shipmentForm")[0].reset();

        },

        error: function (xhr) {

            hideLoading();

            if (xhr.responseText) {

                showNotification(xhr.responseText, false);

            }
            else {

                showNotification("Unable to book shipment.", false);

            }

        }

    });

}

// ===========================================
// Track Shipment by AWB
// ===========================================

function trackShipment() {

    let awb = $("#searchAwb").val().trim();

    if (awb === "") {

        showNotification("Please enter an AWB Number.", false);

        return;

    }

    showLoading();

    $.ajax({

        url: apiUrl + "/" + awb,

        type: "GET",

        success: function (shipment) {

            hideLoading();

            $("#trackResult").html(`
                <div class="track-card">

                    <h3>Shipment Found</h3>

                    <p><strong>AWB:</strong> ${shipment.awbNumber}</p>

                    <p><strong>Sender:</strong> ${shipment.senderName}</p>

                    <p><strong>Receiver:</strong> ${shipment.receiverName}</p>

                    <p><strong>Route:</strong> ${shipment.origin} → ${shipment.destination}</p>

                    <p><strong>Weight:</strong> ${shipment.weightKg} Kg</p>

                    <p><strong>Status:</strong> ${shipment.status}</p>

                </div>
            `);

        },

        error: function () {

            hideLoading();

            $("#trackResult").html(`
                <div class="error">

                    Shipment not found.

                </div>
            `);

        }

    });

}

// ===========================================
// Update Shipment Status
// ===========================================

function updateShipmentStatus(awb, status) {

    showLoading();

    $.ajax({

        url: apiUrl + "/" + awb + "/status",

        type: "PUT",

        contentType: "application/json",

        data: JSON.stringify({

            status: status

        }),

        success: function () {

            hideLoading();

            showNotification("Shipment status updated.");

            loadShipments();

            loadStats();

        },

        error: function () {

            hideLoading();

            showNotification("Unable to update shipment status.", false);

        }

    });

}


javascript
// ===========================================
// Delete Shipment
// ===========================================

function deleteShipment(id) {

    // Ask user before deleting
    if (!confirm("Are you sure you want to delete this shipment?")) {
        return;
    }

    showLoading();

    $.ajax({

        url: apiUrl + "/" + id,

        type: "DELETE",

        success: function () {

            hideLoading();

            showNotification("Shipment deleted successfully.");

            // Reload table
            loadShipments();

            // Reload statistics
            loadStats();

        },

        error: function () {

            hideLoading();

            showNotification("Unable to delete shipment.", false);

        }

    });

}



// ===========================================
// Filter Shipments
// ===========================================

function filterShipments() {

    let selectedStatus = $("#statusFilter").val();

    if (selectedStatus === "All") {

        renderShipmentTable(allShipments);

        return;

    }

    let filteredShipments = allShipments.filter(function (shipment) {

        return shipment.status === selectedStatus;

    });

    renderShipmentTable(filteredShipments);

}

