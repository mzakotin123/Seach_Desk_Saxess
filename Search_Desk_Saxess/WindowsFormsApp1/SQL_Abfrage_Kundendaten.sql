USE [EODB]
GO

SELECT			DATEV.v_eosd_Leistungsempfaenger.Unternehmensbezeichnung AS 'Unternehmen',
				DATEV.v_eosd_Leistungsempfaenger.Strasse AS 'LE_Strasse, HausNr.',
				DATEV.v_eosd_Leistungsempfaenger.PLZ AS 'LE_PLZ',
				DATEV.v_eosd_Leistungsempfaenger.Ort AS 'LE_Ort',
				DATEV.u_sdv_mandant.mdtbez AS 'Mandantenbezeichnung',
				DATEV.u_sdv_mandant.mdtnr AS 'MandantenNr.',
				DATEV.u_fkt_gebuehrpos.leistzeitpunkt AS 'Leistungszeitpunkt',
				DATEV.u_fkt_gebuehrpos.rechnr AS 'Rechnungsnummer',
				DATEV.u_fkt_gebuehrpos.rechtext AS 'Bezeichnung',
				DATEV.u_fkt_gebuehrpos.indrecht AS 'Paragraph -> Absatz -> Nummer - Gesetz',
				DATEV.u_auf_auftrag.Vj AS 'Zeitraum',
				DATEV.u_fkt_gebuehrpos.poswert AS 'Gegenstandswert',
				DATEV.u_fkt_gebuehrpos.gebzaehler AS 'Zähler',
				DATEV.u_fkt_gebuehrpos.gebnenner AS 'Nenner',
				DATEV.u_fkt_gebuehrpos.satzvon AS 'Satz',
				DATEV.u_fkt_gebuehrpos.gebuehr AS 'Betrag in Euro',
				DATEV.u_fkt_gebuehrpos.gebart AS 'Gebührenart',
				DATEV.u_fkt_gebuehrpos.pfggebpo AS 'Betrag Auslagen'
							      
  FROM  DATEV.u_fkt_gebuehrpos 
		INNER JOIN DATEV.u_auf_auftrag ON DATEV.u_fkt_gebuehrpos.auftrnr = DATEV.u_auf_auftrag.Auftrnr
									   AND DATEV.u_fkt_gebuehrpos.aj = DATEV.u_auf_auftrag.aj
		INNER JOIN DATEV.u_sdv_mandant ON DATEV.u_auf_auftrag.MandantID = DATEV.u_sdv_mandant.mdtid_guid 
		INNER JOIN DATEV.v_eosd_Leistungsempfaenger ON DATEV.u_sdv_mandant.mdtid_guid = DATEV.v_eosd_Leistungsempfaenger.MandantId
													AND DATEV.v_eosd_Leistungsempfaenger.AnschriftGeaendert = 1
  
  
  WHERE		DATEV.u_fkt_gebuehrpos.rechnr = 201350
		AND DATEV.u_auf_auftrag.Auftrnr = 1035
		AND DATEV.u_auf_auftrag.Vj = 2019
GO