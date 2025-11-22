function datumKiir(){
    let honapArray=["január", "február", "március", "április", "május", "június", "július", "augusztus", "szeptember", "október", "november", "december"]
    const ma=new Date();
    const ev=ma.getFullYear();
    const honap=ma.getMonth();
    const nap=ma.getDate();
    let honapNev=honapArray[honap];
    
    document.getElementById('datum').innerHTML=`${ev}. ${honapNev}. ${nap}.`;
    
}

async function handleLogin(){
    

    const email=document.querySelector('.textinput').value;
    const password=document.querySelector('.passwordinput').value;

    const loginData = {
        email: email,
        password: password
    };

    try {
        const response = await fetch(`http://localhost:5054/User/login`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(loginData)
        });
        const visszajelzes=document.querySelector('#visszajelzes');

        if (!response.ok) {
            visszajelzes.innerText="Sikertelen bejelentkezés!";
            visszajelzes.style.color="red";
            visszajelzes.style.textAlign="center";
            document.querySelector('.textinput').value="";            
            document.querySelector('.passwordinput').value="";
            return;
        }

        const user = await response.json();
        
        visszajelzes.style.textAlign="center";
        visszajelzes.innerText="Sikeres bejelentkezés!";
        visszajelzes.style.color="green";
        sessionStorage.setItem('currentUser', JSON.stringify(user));
        setTimeout(()=>{
            window.location.href = "logedinpages/main.html";
        },3000);
        
    } catch (error) {
        console.error("Hiba:", error);
        alert("Hiba történt a bejelentkezéskor.");
    }

}

window.onload = function () {
    datumKiir();
    const loginButton = document.getElementById("loginBtn");
    if (loginButton) {
        loginButton.addEventListener("click", handleLogin);
    }

    if (window.location.pathname.includes("main.html") || window.location.pathname.includes("diakokli.html") || window.location.pathname.includes("tanarokli.html") || window.location.pathname.includes("rolunkli.html")
    || window.location.pathname.includes("targyakli.html") || window.location.pathname.includes("esemenyekli.html")
    || window.location.pathname.includes("hirekli.html") || window.location.pathname.includes("naptarli.html")) {
        loadProfileData();
    }
}


async function loadProfileData(){

    userData=sessionStorage.getItem('currentUser');
    if (!userData) {
        console.log("Nincs bejelentkezett felhasználó");
        return;
    }

    const user=JSON.parse(userData);
    console.log(user);
    try{
        const response=await fetch(`http://localhost:5054/User/getUserById/${user.id}`,{
            method: 'GET',
            headers: {
                'Content-Type': 'application/json'
            }

            
        });

        if(!response.ok){
            throw new Error("Nem sikerült lekérni az adatokat");
        }

        const updatedUser = await response.json();
        // Frissítjük a tárolt adatokat
        sessionStorage.setItem('currentUser', JSON.stringify(updatedUser));
        
        // Megjelenítjük a profil adatokat
        displayProfileInfo(updatedUser);
    } catch (error) {
        console.error("Hiba a felhasználói adatok betöltésekor:", error);
        // Ha nem sikerül a frissítés, megjelenítjük a tárolt adatokat
        displayProfileInfo(user);
    }
}

function displayProfileInfo(user){
    const profileInfo = document.querySelector('.profile-info');
    if (!profileInfo) return;

    let role='';
    if (user.identity==0){
        role="tanuló";
    }
    else if (user.identity==1) {
        role="szülő";
    } 
    else if(user.identity==2){
        role="tanár;"
    }
    else {
        role="adminisztrátor";
    }

    document.querySelector('.kijelentkezes').style.position = 'relative';
    document.querySelector('.kijelentkezes').style.top = '0';
    document.querySelector('.kijelentkezes').style.display = 'block';
    document.querySelector('.kijelentkezes').style.color = 'red';


    profileInfo.innerHTML = `
        <h3>${user.name}</h3>
        <p>Email: ${user.email}</p>
        <p>Felhasználó típus: ${role}</p>
        <a href="#" class="edit-profile">Profil szerkesztése</a>
        <a href="../../index.html" class="kijelentkezes">Kijelentkezés</a>
    `;
}
    










