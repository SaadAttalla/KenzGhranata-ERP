const api = "/api/customers";

document.addEventListener("DOMContentLoaded", () => {

    loadCustomers();

});


async function loadCustomers() {

    try {

        const response = await fetch(api);

        if (!response.ok)
            throw new Error("Failed to load customers");

        const customers = await response.json();

        let rows = "";

        customers.forEach(customer => {

            rows += `
            <tr>

                <td>${customer.id}</td>

                <td>${customer.name}</td>

                <td>${customer.phone}</td>

                <td>${customer.email}</td>

                <td>

                    <button class="btn btn-info btn-sm">

                        <i class="fas fa-eye"></i>

                    </button>

                    <button class="btn btn-warning btn-sm">

                        <i class="fas fa-edit"></i>

                    </button>

                    <button
                        class="btn btn-danger btn-sm"
                        onclick="deleteCustomer(${customer.id})">

                        <i class="fas fa-trash"></i>

                    </button>

                </td>

            </tr>
            `;

        });

        document.getElementById("customersTable").innerHTML = rows;

    }

    catch (err) {

        console.error(err);

    }

}



async function deleteCustomer(id) {

    if (!confirm("Delete this customer?"))
        return;

    await fetch(api + "/" + id, {

        method: "DELETE"

    });

    loadCustomers();

}