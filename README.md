#  Parking Lot Management System

A simple and practical **Parking Lot Management System** developed using **C# WinForms**.  
The system simulates a real-world parking lot by managing car entry, payment, and exit in an organized and automated way.

---

##  Project Overview

This project is designed to efficiently manage parking spaces using a **ticket-based system**.  
When a vehicle enters the parking lot, the system generates a unique ticket that stores all related information, such as the entry time, assigned parking slot, and vehicle type.  
The same ticket is later used for payment and exit validation.

The main goal of the project is to reduce manual errors, improve organization, and simulate how modern parking systems operate.

---

##  Features

-  **Car Entry Gate**
  - Allows the user to enter the vehicle license plate.
  - The user selects the vehicle type (Car, SUV, or Truck).
  - The system automatically assigns the first available parking slot.
  - A unique ticket number is generated for each vehicle.

-  **Ticket-Based System**
  - Each vehicle is identified using a unique ticket number.
  - The ticket stores entry time, parking slot, payment status, and vehicle type.

-  **Payment Using Ticket Number**
  - The user enters the ticket number at the Payment Kiosk.
  - The system retrieves the corresponding ticket information.
  - The parking fee is calculated automatically.

-  **Smart Pricing**
  - The total fee is calculated based on:
    - The duration of parking.
    - The type of vehicle.
  - A maximum fee limit is applied to prevent overcharging.

-  **Car Exit Gate**
  - The user enters the ticket number at the exit gate.
  - The system checks whether the ticket is valid and paid.
  - If payment is confirmed, the vehicle is allowed to exit and the parking slot becomes available again.

-  **Real-Time Parking Slots Status**
  - The system displays all parking slots.
  - Each slot is marked as **Available** or **Occupied**.
  - The status updates automatically after entry and exit operations.

-  **Transaction Log**
  - Every completed parking operation is recorded internally.
  - The log includes entry time, exit time, vehicle type, and total fee.
  - This feature can be used later for reporting or analysis.

-  **User-Friendly Interface**
  - The graphical interface is simple and easy to use.
  - The system is divided into clear sections for entry, payment, exit, and parking status.

---

##  System Workflow

### 1️ Car Entry
- The user enters the vehicle’s license plate.
- The vehicle type is selected.
- The system searches for an available parking slot.
- A ticket number is generated and displayed to the user.

### 2️ Payment
- The user enters the ticket number in the Payment Kiosk.
- The system calculates the parking fee based on time and vehicle type.
- The payment status of the ticket is updated.

### 3️ Car Exit
- The user enters the ticket number at the exit gate.
- The system verifies that the ticket is paid.
- The vehicle exits and the assigned parking slot becomes available again.

---

##  Smart Pricing Logic

- The first hour has a fixed base price.
- Each additional hour increases the total fee.
- A maximum fee limit is applied.
- Vehicle type affects the final price:
  - **Car:** Standard pricing
  - **SUV:** Higher pricing
  - **Truck:** Highest pricing

---

## Technologies Used

- **C#**
- **WinForms**
- **.NET Framework**
- **Visual Studio 2022**
