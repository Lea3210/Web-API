
const user1 = JSON.parse(sessionStorage.getItem("user"));

const firstName = document.querySelector("#name")
const lastName = document.querySelector("#lastName")
const password = document.querySelector("#password")
const email = document.querySelector("#email")



email.value = user1.email;
firstName.value = user1.firstName;
lastName.value = user1.lastName;


const update = async () => {
    const id= user1.id
    const firstName = document.querySelector("#name").value
    const lastName = document.querySelector("#lastName").value
    const password = document.querySelector("#password").value
    const email = document.querySelector("#email").value

    // An empty password keeps the current one on the server.
    const updateUser = {
        firstName: firstName || user1.firstName, lastName: lastName || user1.lastName, password, email: email || user1.email
    }

    try {
        const response = await fetch(`api/Users/${id}`, {
            method: "PUT",
            body: JSON.stringify(updateUser),
            headers: { 'Content-Type': "application/json" }
        })

        if (!response.ok)
            throw new Error("error upate details");

        else {
            const updated = await response.json();
            sessionStorage.setItem("user", JSON.stringify(updated))
            alert("your details upduserate")
        }
    }

    catch (e) {
        alert(e.message)
    }
}