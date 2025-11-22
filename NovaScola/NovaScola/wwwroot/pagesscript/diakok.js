

async function display(selectedClass=null) {

    
    let url='http://localhost:5054/Student/getStudentsByClass';

    if (selectedClass !== null) {
        url += `?classId=${selectedClass}`;
    }
    
    const response=await fetch(url);
    const stud=await response.json();
   

    document.querySelector('#stud').innerHTML=''
    students=[]

    const filteredStudents = selectedClass !== null
        ? stud.filter(x => x.attendClass === selectedClass)
        : stud;
    console.log("Filtered:", filteredStudents);
    filteredStudents.map(x=>{
        students.push(x)

        let tr = document.createElement('tr');
        let tdName = document.createElement('td');
        let tdPhoneNumber=document.createElement('td');
        let tdAddress=document.createElement('td');
        let tdEmail=document.createElement('td');

        tdName.innerHTML=x.name ?? 'N/A';
        tdPhoneNumber.innerHTML=x.phoneNumber ?? 'N/A';
        tdAddress.innerHTML=x.address ?? 'N/A';
        tdEmail.innerHTML=x.email ?? 'N/A';

        tr.appendChild(tdName);
        tr.appendChild(tdPhoneNumber);
        tr.appendChild(tdAddress);
        tr.appendChild(tdEmail);

        document.querySelector('#stud').appendChild(tr);

    })
}

document.querySelector('#osztalyinput').addEventListener('change', (e) => {
    const selectedClass = parseInt(e.target.value); // Átalakítjuk számra
    display(selectedClass);
});

display();