
TCP Client-Server Assignment
============================

Objective:
----------
The goal of this assignment is to implement a TCP client-server application in C#. 
The client sends a string to the server, and the server responds by sending the 
current system time 'n' times, where 'n' is determined from a predefined dictionary.
All messages are transferred using Base64 encryption.

This assignment demonstrates:
- TCP network communication
- Dictionary-based data retrieval
- Sending multiple responses
- Encryption/Decryption
- Handling multiple messages in a single connection

---

Folder Structure:
-----------------
SocketAssignment/
|
|-- Client/
|    |-- Program.cs          # TCP Client code
|
|-- Server/
|    |-- Program.cs          # TCP Server code
|
|-- README.txt               # This file

---

How to Run:
-----------

1. Start Server:
   - Open terminal/command prompt
   - Navigate to the Server folder:
       cd Server
   - Run:
       dotnet run
   - Default port: 5000
   - Server will wait for client connections

2. Start Client:
   - Open terminal/command prompt
   - Navigate to the Client folder:
       cd Client
   - Run:
       dotnet run
   - Enter server IP (default: 127.0.0.1)
   - Enter port (default: 5000)
   - Enter message (e.g., SetA-One, SetB-Four)
   - Client console will display server responses

3. Exit Client:
   - Type 'exit' to safely disconnect

---

Example:
--------

Valid Input:
Client Input: SetA-Two

Server Response:
09-05-2020 15:30:30
09-05-2020 15:30:31

Invalid Input:
Client Input: SetX-Z

Server Response:
EMPTY

---

Features:
---------
- TCP client-server communication
- Dictionary lookup (SetA to SetE)
- Sends current time n times based on dictionary value
- Sends "EMPTY" if key not found
- Base64 encryption/decryption for messages
- Supports multiple messages per connection
- Port reuse enabled (avoids socket errors)

---

Notes:
------
- Server and client can run on the same machine or over the same network
- Encryption method: Base64
- Multiple messages can be sent in a single client session
- Ensure folder structure is correct before zipping

---

Submission:
-----------
1. Include:
   - Client/Program.cs
   - Server/Program.cs
   - README.txt
2. Zip the folder as:
   SocketAssignment
3. Submit the zip file via email or online portal
