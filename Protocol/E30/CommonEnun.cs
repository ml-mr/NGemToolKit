using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Xml.Serialization;

namespace NGemToolKit.Protocol.E30
{

    /// <summary>
    /// S10FX 终端ACK
    /// </summary>
    public enum EnumACKC10
    {
        [Description("接受")]
        AcceptedForDisplay = 0,

        [Description("消息不能显示")]
        MessageWillNotBeDisplayed,

        [Description("终端不可用")]
        TerminalNotAvailable,

        [Description("不允许多块")]
        NotAllowedMultiblock
    }
    public enum EnumPPGNT
    {
        [Description("接受")]
        OK = 0,

        [Description("已经存在")]
        AlreadyHave,

        [Description("没有空间了")]
        NoSpace,

        [Description("非法PPID")]
        InvalidPPID,

        [Description("繁忙")]
        Busy,

        [Description("不接受")]
        NotAccept
    }
    /// <summary>
    /// 用于验证Host发送的PP是否正确(S7F27)
    /// </summary>
    public enum EnumACKC7A
    {
        [Description("接收")]
        Accepted = 0,

        [Description("MDLN 不一致")]
        MDLNIsInconsistent,

        [Description("SOFTREV 不一致")]
        SOFTREVIsInconsistent,

        [Description("无效的代码")]
        InvalidCCODE,

        [Description("PPARM 值无效")]
        InvalidPPARMValue
    }
    /// <summary>
    /// S7FX的回复
    /// </summary>
    public enum EnumACK7
    {
        [Description("接受")]
        Accepted = 0,

        [Description("未授予权限")]
        PermissionNotGranted,

        [Description("长度错误")]
        LengthError,

        [Description("矩阵溢出")]
        MatrixOverflow,

        [Description("PPID未找到")]
        PPIDNotFound,

        [Description("不支持模式")]
        ModeUnsupported,
        CommandWillBePerformedWithCompletionSignaledLater

    }
    /// <summary>
    /// 载具类型
    /// </summary>
    public enum EnumPRMtlType
    {
        Carrier = 13,
        Wafer = 14
    }
    public enum EnumMaterialStatus
    {
        [Description("空状态")]
        None = 0,

        [Description("拒绝")]
        Reject,

        [Description("通过")]
        Good,

    }
    /// <summary>
    /// Carrier 移动状态
    /// </summary>
    public enum EnumCarrierMoveStatus
    {
        [Description("到达")]
        MaterialReceived = 0,

        [Description("离开")]
        MaterialRemoved
    }
    /// <summary>
    /// S2F32返回的Binary类型
    /// </summary>
    public enum EnumTIACK
    {
        OK = 0,
        ERROR
    }

    public enum EnumPRRecipeMethod
    {
        [Description("执行当前选择的Recipe，不做参数修改")]
        RecipeOnly = 0,

        [Description("执行带有参数修改的Recipe")]
        RecipeWithVariableTuning
    }

    public enum EnumProcessJobState
    {
        [Description("队列")]
        Queued = 0,

        [Description("设立")]
        SettingUp = 1,

        [Description("等待开始")]
        WaitingForStart = 2,

        [Description("处理")]
        Processing = 3,

        [Description("处理完成")]
        ProcessComplete = 4,

        [Description("执行")]
        Executing = 5,

        [Description("暂停")]
        Pausing = 6,

        [Description("已暂停")]
        Paused = 7,

        [Description("停止")]
        Stopping = 8,

        [Description("异常终止")]
        Aborting = 9,

        [Description("已停止")]
        Stopped = 10,

        [Description("已异常终止")]
        Aborted = 11,

        [Description("已异常终止")]
        Cancel = 12,

        [Description("无状态")]
        NoState = 13,
    }

    /// <summary>
    /// E40 PRJob Service的参数
    /// </summary>
    public enum EnumPRJobMileStone
    {
        PR_Job_Setup = 0,
        PR_Job_Processing,
        PR_Job_Processing_Complete,
        PR_Job_Complete,
        PR_Job_Waiting_for_Start,
    }

    /// <summary>
    /// 系统级设备运行状态
    /// </summary>
    public enum EnumProcessState
    {
        Initial = 1,
        Idle,
        Run,
        Stop,
        Pause,
    }

    public enum EnumSubstProcState
    {
        /// <summary>
        /// 创建Wafer后的默认状态
        /// </summary>
        NeedsProcessing = 0,
        InProcess,
        Processed,
        Aborted,
        Stopped,
        Rejected,
        Lost,
        Skipped,
        NoState,
        ProcessCompleted,
    }
    public enum EnumSubstState
    {
        AtSource = 0,
        AtWork,
        AtDestination
    }
    public enum EnumSubSTType
    {
        Wafer = 0,
        FlatPanel,
        CD,
        Mark

    }
    public enum EnumLoadPort
    {
        LoadPort1 = 1,
        LoadPort2,
        LoadPort3,
        LoadPort4,
    }
    public enum EnumLPAssociationState
    {
        [Description("LP做完Unload")]
        NotAssociated = 0,

        [Description("LP做完Load")]
        Associated
    }
    public enum EnumSubstIDStatus
    {
        NotConfirmed = 0,
        WaitingForhost,
        Confirmed,
        ConfirmationFailed

    }
    /// <summary>
    /// Define Report Acknowledge(DRA)定义报告确认
    /// 指收到S2F33后  S2F34需要回复的状态
    /// </summary>
    public enum EnumDRACK
    {
        [Description("接受")]
        Accept = 0,

        [Description("拒绝 空间不足")]
        DeniedInsufficientSpace = 1,

        [Description("拒绝 无效格式")]
        DeniedInvalidFormat = 2,

        [Description("拒绝 RPTID已经定义")]
        DeniedAtLeastOneRPTIDAlreadyDefined = 3,

        [Description("拒绝 RPTID不存在")]
        DeniedAtLeastVIDDoesNotExist = 4
    }
    /// <summary>
    /// Link Report Acknowledge Code
    /// </summary>
    public enum EnumLRACK
    {
        [Description("接收")]
        Accept = 0,

        [Description("拒绝，空间不足")]
        DeniedInsufficientSpace = 1,

        [Description("拒绝，无效的格式")]
        DeniedInvalidFormat = 2,

        [Description("拒绝。 至少已定义一个 CEID 链接")]
        DeniedAtLeastOneCEIDLinkAlreadyDefined = 3,

        [Description("拒绝。 至少一个 CEID 不存在")]
        DeniedAtLeastOneCEIDDoesNotExist = 4,

        [Description("拒绝。 至少一个 RPTID 不存在")]
        DeniedAtLeastOneRPTIDDoesNotExist = 5
    }

    public enum EnumERACK
    {
        Accept = 0,
        DeniedAtLeastOneCEIDDoesNotExist = 1
    }

    public enum EnumProcessOrder
    {
        [Description("先到达的先处理")]
        ARRIVAL = 0,

        [Description("按照最大吞吐量执行")]
        OPTIMIZE,

        [Description("按照列表执行，即按照队列执行Job")]
        LIST
    }


    /// <summary>
    ///  Carrier动作确认码，1 个字节
    /// </summary>
    public enum EnumCAACK
    {
        [Description("确认，命令已执行")]
        CommandHasBeenPerformed = 0,

        [Description("无效命令")]
        InvalidCommand,

        [Description("现在无法执行")]
        CanNotPerformNow,

        [Description("无效数据或参数")]
        InvalidDataOrArgument,

        [Description("确认，请求将在稍后由事件 发出完成信号的情况下执行")]
        RequestWillBePerformedWithCompletionSignaledLaterByAnEvent,

        [Description("拒绝。 无效状态")]
        RejectedInvalidState,

        [Description("执行错误的命令。")]
        CommandPerformedWithErrors
    }

    /// <summary>
    /// Equipment acknowledge code
    /// </summary>
    public enum EnumEAC
    {
        [Description("确认")]
        Acknowledge = 0,

        [Description("拒绝，至少一个常数不存在")]
        DeniedAtLeastOneConstantDoesNotExist,

        [Description("拒绝，忙碌")]
        DeniedBusy,

        [Description("拒绝，至少有一个常数超出范围")]
        DeniedAtLeastOneConstantOutOfRange,
    }

    /// <summary>
    /// 创建CJob Ack
    /// </summary>
    public enum EnumOBJACK
    {
        SuccessfulCompletionOfRequestedData = 0,
        Error
    }

    public enum EnumPRjobMilestone
    {
        JobSetup = 1,
        JobProcessing,
        JobProcessingComplete,
        JobComplete,
        JobWaitingForStart
    }

    /// <summary>
    ///     Host Command Parameter Acknowledge Code
    /// </summary>
    public enum EnumHCACK
    {
        [Description("确认，命令被执行")]
        AcknowledgeCommandHasBeenPerformed = 0,

        [Description("命令不存在")]
        CommandDoesNotExist,

        [Description("现在无法执行")]
        CannotPerformNow,

        [Description("至少一个参数无效")]
        AtLeastOneParameterIsInvalid,

        [Description("确认，命令将在稍后由事件发出完成信号的情况下执行")]
        AcknowledgeCommandWillBePerformedWithCompletionSignaledLaterByAnEvent,

        [Description("被拒绝，已经处于理想状态")]
        RejectedAlreadyInDesireCondition,

        [Description("不存在这样的对象")]
        NoSuchObjectExists
    }

    /// <summary>
    ///   S2F42  Command Parameter Acknowledge Code
    /// </summary>
    public enum EnumCPACK
    {
        NoError = 0,

        CPNAMENotExist = 1,

        IllegalValueSpecifiedForCPVAL = 2,

        IllegalFormatSpecifiedForCPVAL = 3,

        CPNAMENotValidAsUsed
    }
    /// <summary>
    /// S2F50
    /// </summary>
    public enum EnumCEPACK
    {
        NoError = 0,
        CPNAMENotExist,
        IllegalValueSpecifiedForCPVAL,
        IllegalFormatSpecifiedForCPVAL,
        CPNAMENotValidAsUsed
    }
    public enum EnumE87ErrorCode
    {
        UnsupportedServiceRequested = 1,

        CommandNotValidForCurrentState,

        InsufficientParametersSpecified,

        ParametersImproperlySpecified,

        LoadPortDoesNotExist,

        LoadPortAlreadyInUse,

        ObjectIdentifierInUseDuplicateCarrierID,

        InvalidAttributeValue,

        UnknowAttributeName,

        UnknownObjectInstanceUnknownCarrierID,

        MissingCarrier
    }
    /// <summary>
    /// Recipe操作
    /// </summary>
    public enum EnumPPOperate
    {
        [Description("新建recipe")]
        Create = 1,

        [Description("删除recipe")]
        Delete = 3,

        [Description("更新recipe")]
        Edit = 2,
    }
    /// <summary>
    /// ProcessStart 执行方式
    /// </summary>
    public enum EnumProcessStart
    {
        [Description("自动开始")]
        Auto = 0,

        [Description("手动开始")]
        Manual
    }
    public enum EnumControlJobState
    {
        [Description("Job入队列")]
        Queued = 0,

        [Description("job选中")]
        Selected,

        [Description("等待开始")]
        WaitingForStart,

        [Description("job执行中")]
        Executing,

        [Description("job暂停")]
        Paused,

        [Description("Job完成")]
        Completed,

        [Description("Job激活")]
        Active,

        [Description("Job 中止")]
        Aborted,

        [Description("Job 停止")]
        Stoped,

        [Description("无状态")]
        NoState,
    }
    /// <summary>
    /// 枚举CJob指令
    /// </summary>
    public enum EnumControlJobCommand
    {
        [Description("开始")]
        Start = 1,

        [Description("暂停")]
        Pause,

        [Description("恢复")]
        Resume,

        [Description("取消")]
        Cancel,

        [Description("取消选中")]
        Deselect,

        [Description("停止")]
        Stop,

        [Description("终止")]
        Abort,

        [Description("移动到队列头")]
        HeadOfQueue,
    }
    /// <summary>
    /// ProcessJob 指令
    /// </summary>
    public enum EnumProcessJobCommand
    {
        Stop = 1,
        Canel,
        Resume,
        Pause,
        Abort,
        StartProcess
    }
    /// <summary>
    /// CarrierID 状态
    /// </summary>
    public enum EnumCarrierIDStatus
    {
        [Description("CarrierID没有读到，当Host发送Bing Server或者Carrier Notification service时，Carrier需要置为该状态")]
        IDNotRead = 0,

        [Description("等待Host确认，当设备读取CarrierID失败或者成功时，通知给Host，正在等待Host回应，需要置为该状态")]
        WaitingForHost,

        [Description("验证成功，设备接收到ProceedWithCarrier service，表示Host验证成功，需要置为该状态")]
        IDVerificationOk,

        [Description("验证失败，当Host验证Carrier失败时会发送CancelCarrier service.需要置为该状态")]
        IDVerificationFailed,

        NoState

    }
    /// <summary>
    /// Carrier访问状态
    /// </summary>
    public enum EnumCarrierAccessingStatus
    {
        [Description("没有访问，Carrier可以搬走")]
        NotAccessed = 0,

        [Description("在访问状态，Carrier不能搬走")]
        InAccess,

        [Description("完成，Carrier可以搬走")]
        CarrierComplete,

        [Description("停止，Carrier可以搬走")]
        CarrierStopped,

        NoState
    }
    /// <summary>
    /// Wafer状态
    /// </summary>
    public enum EnumWaferStatus
    {
        /// <summary>
        /// 未定义
        /// </summary>
        [Description("未定义")]
        Undefine = 0,

        /// <summary>
        /// 空Wafer，没有Wafer
        /// </summary>
        [Description("空Wafer，没有Wafer")]
        Empty,

        /// <summary>
        /// 无法检测
        /// </summary>
        [Description("无法检测")]
        NotEmpty,

        /// <summary>
        /// 位置正确，成功检测到Wafer
        /// </summary>
        [Description("位置正确，成功检测到Wafer")]
        Correctlyoccupied,

        /// <summary>
        /// 叠片,有两片或以上Wafer重叠在一起
        /// </summary>
        [Description("叠片,有两片或以上Wafer重叠在一起")]
        DoubleSlotted = 4,

        /// <summary>
        /// 斜插片，Wafer垮槽了
        /// </summary>
        [Description("斜插片，Wafer垮槽了")]
        CrossSlotted = 5
    }
    /// <summary>
    /// Wafer Mapping状态
    /// </summary>
    public enum EnumSlotMapStatus
    {
        [Description("初始状态，即刚开始mapping时")]
        SlotMapNotRead = 0,

        [Description("等待Host确认")]
        WaitingForHost,

        [Description("验证成功，mapping后和Host的预设值一样，Host验证成功")]
        SlotMapVerificationOk,

        [Description("验证失败，设备mapping完成后，发送给Host验证，但是Host验证失败(实际Mapping和Host预设不符合)时，需要置为该状态")]
        SlotMapVerificationFailed

    }
    /// <summary>
    /// Carrier 访问方式
    /// </summary>
    public enum EnumAccessMode
    {
        [Description("自动模式")]
        Auto = 0,

        [Description("手动模式")]
        Manual
    }
    /// <summary>
    /// Carrier执行动作
    /// </summary>
    public enum EnumCarrierAction
    {
        [Description("绑定PortID和CarrierID")]
        Bind = 0,

        [Description("取消绑定")]
        CanelBind,

        /// <summary>
        /// 在S3F17,
        /// 验证CarrierID时，Host会发送该命令给设备，就表示Host已经验证CarrierID失败
        /// CarrierID的状态会变成 WaitForStart---->IDVerificationFailed
        /// 验证SlotMap时，Host会发送该命令给设备，就表示Host已经验证SlotMap失败
        /// Slotmap的状态会变成 WaitForStart---->SlotmapVerificationFailed
        /// </summary>
        [Description("取消绑定")]
        CanelCarrier,

        [Description("取消LoadPort和Carrier的绑定")]
        CancelCarrierAtPort,

        [Description("取消确认Carrier")]
        CancelCarrierNotification,

        [Description("取消拿走Carrier")]
        CancelCarrierOut,

        [Description("放入Carrier")]
        CarrierIn,

        [Description("移走Carrier")]
        CarrierOut,

        [Description("CarrierID确认")]
        CarrierNotification,

        [Description("重新创建Carrier")]
        CarrierReCreate,

        [Description("Carrier做Unload")]
        CarrierRelease,

        [Description("Carrier确认")]
        ProceedWithCarrier
    }

    public enum EnumGemCommunicationState
    {
        Disabled = 0,
        NotCommunicating,
        Communicating
    }
    public enum EnumHostReqControlState
    {
        /// <summary>
        /// Host请求设备下线
        /// </summary>
        RequestOffLine = 0,

        /// <summary>
        /// Host请求设备上线
        /// </summary>
        RequestOnLine = 1,
    }

    /// <summary>
    /// EAP控制状态
    /// </summary>
    public enum EnumControlState
    {
        /// <summary>
        /// 设备离线
        /// </summary>
        EquipmentOffLine = 1,

        /// <summary>
        /// 设备尝试上线
        /// </summary>
        AttemptOnLine,

        /// <summary>
        /// Host下线
        /// </summary>
        HostOffLine,

        /// <summary>
        /// 设备上线本地模式
        /// </summary>
        OnlineLocal,

        /// <summary>
        /// 设备上线远程模式
        /// </summary>
        OnlineRemote
    }
    public enum EnumRecipeOperation
    {
        [Description("Recipe创建")]
        RecipeCreate = 1,

        [Description("Recipe删除")]
        RecipeDelete = 2,

        [Description("Recipe更新")]
        RecipeUpdate = 3,

        [Description("Recipe上传")]
        RecipeUpload = 4,

        [Description("Recipe下载")]
        RecipeDownload = 5,

        [Description("Recipe查询")]
        RecipeQuery = 6,
    }
    public enum EnumReason
    {
        VerificationNeeded = 0,
        VerificationByEquipmentUnsuccessful,
        ReadFail,
        ImproperWaferPosition
    }
    public enum EnumPortAction
    {
        ChangeServiceStatus = 0,
        ReserveatPort,
        CancelReservationatPort
    }

    public enum EnumUsage
    {
        Test = 0,
        Dummy,
        Product,
        Filler

    }
    /// <summary>
    /// SESC模式枚举
    /// </summary>
    public enum SescMode
    {
        [XmlEnum("HSMS")]
        [Description("通讯方式为TCP/IP，默认使用该模式")]
        HSMS = 0,

        [XmlEnum("SESCI")]
        [Description("通讯方式为串口")]
        SESCI
    }
    /// <summary>
    /// HSMS连接模式
    /// </summary>
    public enum HsmsConnectMode
    {
        [XmlEnum("Passive")]
        [Description("可以理解设备作为服务端，被动收发消息")]
        Passive = 0,

        [XmlEnum("Active")]
        [Description("可以理解设备作为客户端，主动收发消息")]
        Active
    }
    /// <summary>
    /// Map数据格式
    /// </summary>
    public enum EnumMAPFormat
    {
        [Description("行格式")]
        RowFormat = 0,

        [Description("数组格式")]
        Array,

        [Description("坐标格式")]
        CoordinateFormat
    }
    /// <summary>
    /// MapData IDTYPE S12F7 S12F9 S12F11会用到
    /// </summary>
    public enum EnumIDType
    {
        [Description("晶圆ID")]
        WaferID = 0,

        [Description("晶圆盒ID")]
        WaferCassettrID,

        [Description("胶片帧ID")]
        FilmFrameID

    }
    /// <summary>
    /// MapDataACK S12F7 S12F9 S12F11会用到
    /// </summary>
    public enum EnumMapDataAck
    {
        [Description("接收成功")]
        MapRecived = 0,

        [Description("格式错误")]
        FormatError,

        [Description("WaferID不匹配")]
        NoIDMatch,

        [Description("中止或者丢弃MapData")]
        AbortOrDiscardMap

    }
    /// <summary>
    /// S12F19 Map Error
    /// </summary>
    public enum EnumMapError
    {
        [Description("WaferID 没找到")]
        IDNotFound = 0,

        [Description("无效数据")]
        InvalidData,

        [Description("格式错误")]
        FormatError,
    }
    public enum EnumJobCommandErrCode
    {
        UnknownObjectInstance = 3,

        [Description("参数设置不当")]
        ParametersImproperlySpecified = 12,

        [Description("指定的参数设置不足")]
        InsufficientParametersSpecified = 13,

        [Description("在当前状态下不能执行该命令")]
        CommandNotValidForCurrentState = 17,

        [Description("Job已经在停止状态")]
        JobStopped = 26,

        [Description("Job已经在中止状态")]
        JobAborted = 25,
        Busy = 15,

        [Description("ID已经在使用")]
        ObjectIdentifierInUse,

        [Description("请求不支持的选项")]
        UnsupportedOptionRequested,
    }
    public enum EnumPJobCompleteErrCode
    {
        NoMaterialAltered,
        MaterialPartiallyProcessed,
        AllMaterialProcessed,
        RecipeSpecificationRelatedError,
        FailedDuringProcessing,
        FailedWhileNotProcessing,
        FailedDueToLackOfMaterial,
        JobAborted,
        JobStopped,
        JobCancelled

    }
    public enum EnumTransferState
    {
        OutOfService = 0,
        InService,
        TransferReady,
        ReadyToLoad,
        ReadyToUnload,
        TransferBlocked,
        NoState
    }
    /// <summary>
    /// 设备Log对象类型
    /// </summary>
    public enum EnumEquipLogType
    {
        Carrier = 1,
        CJob,
        PJob,
        Substrate,
        System,
        Event,
        SV,
        DV,
        EC,
        DIAGem
    }
}
