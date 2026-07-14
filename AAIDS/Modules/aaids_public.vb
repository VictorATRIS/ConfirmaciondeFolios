Module aaids_public
    Public sql, conexionERP, conexionGACS, conexionPlanta As String

<<<<<<< HEAD
    Public _RevisionSISTEMA As String = "26.03" '
=======
    Public _RevisionSISTEMA As String = "26.07" '
    Public _RevisionPrueba As Integer = 0
>>>>>>> SB_RPT_SEGUNDO_DTL


    'Variables 3 puntos de control
    Public var_folio_formt As String
    Public var_operator_num As String
    Public var_operator_line As String
    Public var_tipo_entrd As String

    'Variables Comentarios Graficas
    Public var_graphic_comment As String

    'Variables globales de defectos

    Public _var_defects_detail_line As String
    Public _var_defects_detail_defect As String
    Public _var_defects_date_ini As String
    Public _var_defects_date_fin As String
    Public _var_defects_byday_date As String
    Public _var_monitor_segundos_tm As Int16


    Public var_adm_usr_abnormal, var_folio_abnormal, var_area_abnormal As String
    Public _var_anormal_rango, _var_anormal_descr As String

    Public var_flag_elimina As Boolean

    'Variables de modulo de produccion
    Public _var_production_plant As String
    Public _var_production_line As String
    Public _var_production_date As Date
    Public _var_production_target As Int32
    Public _var_production_actual As Int32
    Public file_path As String


    'Variables de modulo de monitor
    Public _var_monitor_plant As String
    Public _var_monitor_line As String
    Public _var_monitor_line_nm As String

    Public _var_flag_form As Boolean

    Public _var_monitor_lineMASTER As String
    Public _var_monitor_line_nmMASTER As String

    Public _var_monitor_line_BK As String
    Public _var_monitor_station_BK As String

    Public _var_monitor_department As String
    Public _var_monitor_issues_login As Boolean
    Public _var_monitor_attend As String
    Public _var_monitor_Server_dt As DateTime
    Public _var_monitor_ChangeP As String
    Public _var_monitor_admin_usr As Boolean

    Public _var_downtime_reasons As Boolean
    Public _var_downtime_station As String


    Public ClaveAutoriza As Boolean
    Public NoAutoriza As String
    Public _RevisionActual As Int16
    Public _direccion_imagenes As String

    Public _SegundosEncinte As Int16
    Public _SegundosVisualesQA As Int16

    Public _Rojos_Hora As String


End Module
