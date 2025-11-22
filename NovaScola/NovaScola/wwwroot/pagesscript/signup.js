document.getElementById('bejelentkezes').addEventListener('submit', async function (e) {
    e.preventDefault();
    
    const nev=document.querySelector('.nameinput').value;
    const email=document.querySelector('.textinput').value;
    const jelszo=document.querySelector('.passwordinput').value;
    const ftipus=document.querySelector('.textfelhasznalotipus').value;

    if (!nev || !email || !jelszo){
        alert("Minden mező kitöltése kötelező");
    }

    

    const registerData = {
        name: nev,
        email: email,
        password: jelszo,
        Identity: ftipus

    };

    try{
        const response = await fetch(`http://localhost:5054/User/register`, {
            method: 'POST',
            headers:{
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(registerData)
        });

        if(response.ok){
            alert("Sikeres regisztráció!");
            setTimeout(()=>{
                window.location.href="../pages/login.html";
            }, 3000);
            
        }

        else{
            alert("Sikertelen regisztráció");
            setTimeout(()=>{
                window.location.href="../index.html";
            }, 3000);
        }
    }
    catch(e){
        alert("Hiba történt a regisztráció során: " + e );
    }
});

/*window.onload = function(){
    const registerBtn=document.querySelector('.logingomb');
    if(registerBtn){
        registerBtn.addEventListener("click", handleRegister);
    }
}*/




