# -*- coding: utf-8 -*-
"""
Created on Tue Nov 12 22:02:24 2024

@author: Cristobal Morales
"""

#Reparaciones
Batidora=['Aspa Batidora', 'Motor Batidora']
ValBatidora=[5000, 12000]
Picadora=["Cortador", "Soldar Pieza", "Cambio Motor"]
ValPicadora=[6000, 3000, 7000]
Tostadora=["Regulador", "Enchufe"]
ValTostadora=[1000, 6500]
Microondas=["Soporte plato", "Botones", "Fuente de Poder"]
ValMicroondas=[15000, 25000, 18500]
SacaJugo=["Recipiente", "Botones"]
ValSacaJugo=[9500, 5500]

#Repuestos
Registros=[]
RegistrosNom=[]
RegistroEquipo=[""]
TipEquipo=['batidora', 'picadora', 'tostadora', 'microondas', 'sacajugo']
cont=0
salir="Si"
tipo=""
total=0
sino=""
total1=0
total2=0

while salir=="Si":
    print("----Servicio Técnico----")
    print("1: Registrar cliente nuevo ")
    print("2: Reparaciones")
    print("3: Repuestos ")
    print("4: Calcular Monto Final")
    Opcion=input("Elija Alguna Opción (1,2,3,4): ")
    
    if Opcion=="1":
        nombre=input("Ingrese su nombre: ").lower()
        RegistrosNom.append(nombre)
        print("Batidora, Picadora, Tostadora, Microondas, SacaJugo")
        equipo=input("Ingrese el equipo: ").lower()
        
        if equipo in TipEquipo:
            RegistroEquipo[0]=equipo
            Registros.append(nombre+equipo)
            print(Registros)
        else:
            print("Error de datos, volver a ingresar")
    
    elif Opcion=="2":
        nombre=input("Ingrese su nombre: ").lower()
        if nombre in RegistrosNom:
            print("Usuario encontrado, bienvenido", nombre)
            equipo=RegistroEquipo[0]
            if equipo=='batidora':
                print(Batidora)
                print("Precios: ", ValBatidora)
                rep=input("Elija su reparación: ").lower()
                if rep==Batidora[0].lower():
                    total1+= ValBatidora[0]
                elif rep==Batidora[1].lower():
                    total1+=ValBatidora[1]
            
            elif equipo =='picadora':
                print(Picadora)
                print("Precios: ", ValPicadora)
                rep=input("Elija su reparación: ").lower()
                if rep==Picadora[0].lower():
                    total1+= ValPicadora[0]
                elif rep==Picadora[1].lower():
                    total1+=ValPicadora[1]
                elif rep ==Picadora[2].lower():
                    total1+= ValPicadora[2]

            elif equipo=='tostadora':
                print(Tostadora)
                print("Precios: ", ValTostadora)
                rep= input("Elija su reparación: ").lower()
                if rep== Tostadora[0].lower():
                    total1+=ValTostadora[0]
                elif rep ==Tostadora[1].lower():
                    total1+=ValTostadora[1]

            elif equipo=='microondas':
                print(Microondas)
                print("Precios: ", ValMicroondas)
                rep = input("Elija su reparación: ").lower()
                if rep == Microondas[0].lower():
                    total1 += ValMicroondas[0]
                elif rep == Microondas[1].lower():
                    total1 += ValMicroondas[1]
                elif rep == Microondas[2].lower():
                    total1 += ValMicroondas[2]

            elif equipo == 'sacajugo':
                print(SacaJugo)
                print("Precios: ",ValSacaJugo)
                rep = input("Elija su reparación: ").lower()
                if rep == SacaJugo[0].lower():
                    total1+=ValSacaJugo[0]
                elif rep == SacaJugo[1].lower():
                    total1+=ValSacaJugo[1]
            
            
    elif Opcion == "3":
        nombre = input("Ingrese su nombre: ").lower()
        if nombre in RegistrosNom:
            equipo = RegistroEquipo[0]
            if equipo == 'batidora':
                print("Repuestos para Batidora: Aspa=$2000, Motor Batidora=$5500")
                eleccion = input().lower()
                if eleccion == "aspa":
                    total2 += 2000
                    sino = input("Desea agregar otro repuesto?(Si/No): ").lower()
                elif eleccion == "motor batidora":
                    total2 += 5500
                    sino = input("Desea agregar otro repuesto?(Si/No): ").lower()
                
                while sino == "si":
                    print("Repuestos para Batidora: Aspa=$2000, Motor Batidora=$5500")
                    eleccion = input().lower()
                    if eleccion == "aspa":
                        total2 += 2000
                    elif eleccion == "motor batidora":
                        total2 += 5500
                    sino = input("Desea agregar otro repuesto?(Si/No): ").lower()
            
            elif equipo == 'picadora':
                print("Repuestos para Picadora: Cortador=$3000, Soldar Pieza=$6000, Cambio Motor=$3500")
                eleccion = input().lower()
                if eleccion == "cortador":
                    total2 += 3000
                    sino = input("Desea agregar otro repuesto?(Si/No): ").lower()
                elif eleccion == "soldar pieza":
                    total2 += 6000
                    sino = input("Desea agregar otro repuesto?(Si/No): ").lower()
                elif eleccion == "cambio motor":
                    total2 += 3500
                    sino = input("Desea agregar otro repuesto?(Si/No): ").lower()
                
                while sino == "si":
                    print("Repuestos para Picadora: Cortador=$3000, Soldar Pieza=$6000, Cambio Motor=$3500")
                    eleccion = input().lower()
                    if eleccion == "cortador":
                        total2 += 3000
                    elif eleccion == "soldar pieza":
                        total2 += 6000
                    elif eleccion == "cambio motor":
                        total2 += 3500
                    sino = input("Desea agregar otro repuesto?(Si/No): ").lower()
            
            elif equipo == 'tostadora':
                print("Repuestos para Tostadora: Regulador=$5500, Enchufe=$7000")
                eleccion = input().lower()
                if eleccion == "regulador":
                    total2 += 5500
                    sino = input("Desea agregar otro repuesto?(Si/No): ").lower()
                elif eleccion == "enchufe":
                    total2 += 7000
                    sino = input("Desea agregar otro repuesto?(Si/No): ").lower()
                
                while sino == "si":
                    print("Repuestos para Tostadora: Regulador=$5500, Enchufe=$7000")
                    eleccion = input().lower()
                    if eleccion == "regulador":
                        total2 += 5500
                    elif eleccion == "enchufe":
                        total2 += 7000
                    sino = input("Desea agregar otro repuesto?(Si/No): ").lower()
            
            elif equipo == 'microondas':
                print("Repuestos para Microondas: Soporte Plato=$30000, Botones=$15000, Fuente de Poder=$8500")
                eleccion = input().lower()
                if eleccion == "soporte plato":
                    total2 += 30000
                    sino = input("Desea agregar otro repuesto?(Si/No): ").lower()
                elif eleccion == "botones":
                    total2 += 15000
                    sino = input("Desea agregar otro repuesto?(Si/No): ").lower()
                elif eleccion == "fuente de poder":
                    total2 += 8500
                    sino = input("Desea agregar otro repuesto?(Si/No): ").lower()
                
                while sino == "si":
                    print("Repuestos para Microondas: Soporte Plato=$30000, Botones=$15000, Fuente de Poder=$8500")
                    eleccion = input().lower()
                    if eleccion == "soporte plato":
                        total2 += 30000
                    elif eleccion == "botones":
                        total2 += 15000
                    elif eleccion == "fuente de poder":
                        total2 += 8500
                    sino = input("Desea agregar otro repuesto?(Si/No): ").lower()
            
            elif equipo == 'sacajugo':
                print("Repuestos para SacaJugo: Recipiente=$6000, Botones=$9500")
                eleccion = input().lower()
                if eleccion == "recipiente":
                    total2 += 6000
                    sino = input("Desea agregar otro repuesto?(Si/No): ").lower()
                elif eleccion == "botones":
                    total2 += 9500
                    sino = input("Desea agregar otro repuesto?(Si/No): ").lower()
                
                while sino == "si":
                    print("Repuestos para SacaJugo: Recipiente=$6000, Botones=$9500")
                    eleccion = input().lower()
                    if eleccion == "recipiente":
                        total2 += 6000
                    elif eleccion == "botones":
                        total2 += 9500
                    sino = input("Desea agregar otro repuesto?(Si/No): ").lower()
            
        else:
            print("Usuario no encontrado")
    
    elif Opcion == "4":
        total = total1 + total2
        print("Total acumulado de reparaciones: ", total1)
        print("Total acumulado de repuestos: ", total2)
        print("Monto Final a Pagar: ", total)
        salir = "no"

print("Total: ", total)
input()

