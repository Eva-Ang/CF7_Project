# Geek Inventory Project

Name: Evangelia Angelidi

Email: euag97@hotmail.com

Github: https://github.com/Eva-Ang


The scope of this project is to setup a web application that serves a list of comic book entries from a database. The user can view, edit, create and delete comics and create also their dependencies, i.e. author.

## Requirements

* .net 9.0
* node v22.18.0

The backend is written in C# and uses Dapper ORM.
To run the backend go to ```/CF7_Project/Geek.Inventory/Geek.Inventory.WebApi``` in a terminal and use the ```dotnet run``` command
After the application starts Swagge documentation is avaiable at http://localhost:5211/swagger/index.html

To authenticate through swagger first use the login endpoint with admin / password as credentials. Then copy the token from the response and got to Authorize at the top of the page. In the field that opens type ```Bearer <token>``` to authorize subsequent calls. Authorization is hardcoded in the backend as this is just a PoC project.

The front end is written in Angular 20. To run the front end use the angluar-cli command ```ng serve``` after opening a terminal under ```/CF7_Project/Geek.Inventory/Geek.Inventory.Site/geek-inventory-app``` To open the web UI visit http://localhost:4200/ in the browser.

The database used is SQLite because of its simplicity. The database is a .db file that can be opened with software like DBeaver for viewing. It is located in ```/CF7_Project/Geek.Inventory/Geek.Inventory.Data```