#include <iostream>
#include <fstream>

using namespace std;



void MostrarNotas();
string QuitarAsterisco(string texto);
void CalcularPromedio();
int main(){
	int opcion = -1;
	
	while (opcion != 0){
		system("cls");
		cout << "1. Mostrar Notas.                 " << endl;
		cout << "2. Calcular Promedio.             " << endl;
		cout << "3. Actualizar Promedios Generales." << endl;
		cout << "0. Salir                          " << endl;
		cout << "Ingrese una opcion: ";
		cin  >> opcion;
		switch (opcion){
			case 0 : { cout << "Hasta la vista..." << endl; break; }
			case 1 : { MostrarNotas(); break; }
			case 2:  { CalcularPromedio(); break;}
			//case 3:  { ActualizarPromediosGenerales(); break;}
			default: { cout << "Error, opcion incorrecta." << endl; break; }			
		}
		system("pause");
	}	
	return 0;
}

void MostrarNotas(){
	string regAlumno, regRamo, regNota;
	string idAlumno, idRamo, Nota;
	int posicion;
	
	fstream archNotas("NOTAS.SEC", ios::in);
	
	if(!archNotas){
		cout<<"NO EXISTE LA CARPETA NOTAS.SEC";
		
	} 
	else{
		
		getline(archNotas, regNota , '\n');
	
		while(regNota!=""){
			
			idAlumno=regNota.substr(0,regNota.find(";"));
			regNota=regNota.substr(regNota.find(";")+1,100);
			idRamo=regNota.substr(0,regNota.find(";"));
			Nota=regNota.substr(regNota.find(";")+1,100);
			
			posicion=(stoi(idAlumno.substr(4,2))-1)*41;
			
			fstream archAlumnos("ALUMNOS.DIR", ios::in);
			archAlumnos.seekg(posicion);
			getline(archAlumnos, regAlumno, '\n');
			archAlumnos.close();
			
			posicion=(stoi(idRamo.substr(4,2))-1)*38;
			
			fstream archRamo("RAMOS.DIR", ios::in);
			archRamo.seekg(posicion);
			getline(archRamo, regRamo, '\n');
			archRamo.close();
			
			
			cout<<QuitarAsterisco(regAlumno.substr(6,30))<<"-"<<QuitarAsterisco(regRamo.substr(6,30))<<"-"<<Nota<<endl;
			
			
		getline(archNotas, regNota, '\n');

		}
		archNotas.close();
	}
}
string QuitarAsterisco(string texto){
	return texto.substr(0, texto.find("*"));

}

void CalcularPromedio(){
	
	string regAlumno, regRamo, regNotas;
	string idAlumno, idRamo, Nota;
	int contador=0, suma=0, posicion;
	
	
	cout<<"ID ALUMNO: ";getline(cin>>ws,idAlumno);
	cout<<"ID RAMO: ";getline(cin>>ws,idRamo);
		
	posicion=(stoi(idAlumno.substr(4,2))-1)*41;	
	fstream archAlumnos("ALUMNOS.DIR", ios::in);
	archAlumnos.seekg(posicion);
	getline(archAlumnos, regAlumno, '\n');
	archAlumnos.close();
	
	posicion=(stoi(idRamo.substr(4,2))-1)*38;		
	fstream archRamo("RAMOS.DIR", ios::in);
	archRamo.seekg(posicion);
	getline(archRamo, regRamo, '\n');
	archRamo.close();
	
	fstream archNotas("NOTAS.SEC", ios::in);
	getline(archNotas, regNotas, '\n');
	
	while(regNotas!=""){
		
		cout<<regNotas.substr(0,6)<<regNotas.substr(7,6)<<regNotas.substr(14,3)<<endl;
		if(idAlumno==regNotas.substr(0,6) and idRamo==regNotas.substr(7,6) ){
			suma=suma+stoi(regNotas.substr(14,3));
			contador++;
		}
	getline(archNotas, regNotas, '\n');	
	}
	

	cout<<idAlumno<<"-"<<QuitarAsterisco(regAlumno.substr(6,30))<<endl;
	cout<<idRamo<<"-"<<QuitarAsterisco(regRamo.substr(6,30))<<endl;
	
	if(contador==0){
	cout<<"SIN NOTA ";
	}
	else{
		cout<<"NOTA: "<<suma/contador<<endl;
	}
}

