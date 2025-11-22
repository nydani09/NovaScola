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

async function download() {
    try {
        const response = await fetch('http://localhost:5054', { // Adj pontos végpontot
            mode: 'cors', // Explicit CORS kérés
            headers: {
                'Content-Type': 'application/json'
            }
        });
        
        if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`);
        
        const data = await response.json();
        console.log('Data received:', data);
    } catch (error) {
        console.error('Fetch error:', error);
    }
}
