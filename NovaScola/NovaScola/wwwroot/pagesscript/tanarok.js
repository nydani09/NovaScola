async function display(){
    try {
        const response = await fetch("http://localhost:5054/Teacher/getAllTeachers");
        if (!response.ok) throw new Error("Hálózati hiba");
        
        const teachers = await response.json();
        const tableBody = document.querySelector('#teach');
        tableBody.innerHTML = '';

        teachers.forEach(teacher => {
            const tr = document.createElement('tr');
            
            tr.innerHTML = `
                <td>${teacher.name}</td>
                <td>${teacher.phoneNumber}</td>
                <td>${teacher.adress}</td>
                <td>${teacher.email}</td>
                <td>${teacher.subject}</td>
            `;
            
            tableBody.appendChild(tr);
        });
    } catch (error) {
        console.error("Hiba történt:", error);
        document.querySelector('#teach').innerHTML = '<tr><td colspan="5">Nem sikerült betölteni az adatokat</td></tr>';
    }
}

document.addEventListener('DOMContentLoaded', display);