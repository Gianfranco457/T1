def ejer2():

    tipo_carrera=input("ingrese el tipo de carrera: ")
    match (carrera):
        case "medicina":
            costo_ciclo=22.500
        case "enfermeria":
            costo_ciclo=15.300
        case "psicologia":
            costo_ciclo=12.000
        case "nutricion":
            costo_ciclo=10.000
        case "electronica":
            costo_ciclo=17.000
        case "sistemas":
            costo_ciclo=17.500
        case "industrial":
            costo_ciclo=17.500
        case "mecatronica":
            costo_ciclo=20.300
        case "administracion":
            costo_ciclo=13.500
        case "contabilidad":
            costo_ciclo=14.000
        case "marketing":
            costo_ciclo=16.700
        case "inicial":
            costo_ciclo=10.000
        case "primaria":
            costo_ciclo=12.000
        case "secundaria":
            costo_ciclo=12.000
        case _: print("carrera no valida")


    credito=int(input)

    if 1<credito<12:
        paga=costo_ciclo * 0.75
    if 13<credito<22:
        paga=costo_ciclo*1
    if 23<credito<=26:
        paga=pago_total * 1.15
    else:
        print("ningun credito")
        paga=print("error ningun credito añadido")


    if promedio_notas>=16:
        paga=pago_total-0.10
    else:
        promedio<16
        paga=print("no accede al descuento")
    if nacional:
        paga=pago_total*015
    else:
        paga=pago_total
    if pago_completo:
       paga=paga_total-0.05
    else:
        paga=paga_total+0.5



















ejer2()




    

