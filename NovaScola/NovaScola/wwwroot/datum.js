function datumKiir(){
    let honapArray=["január", "február", "március", "április", "május", "június", "július", "augusztus", "szeptember", "október", "november", "december"]
    const ma=new Date();
    const ev=ma.getFullYear();
    const honap=ma.getMonth();
    const nap=ma.getDate();
    let honapNev=honapArray[honap];
    
    document.getElementById('datum').innerHTML=`${ev}. ${honapNev}. ${nap}.`;
    
}


datumKiir();