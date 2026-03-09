#include <ics/EmbedLibrary.h>
#include <pthread.h>
#include <semaphore.h>
#include <unistd.h>
#include <string.h>
#include <stdlib.h>
#include <time.h>
#include <errno.h>
#include <sys/queue.h>
#include <sys/time.h>

#ifdef __cplusplus
extern "C" {
#endif

El_Thread_t El_CreateThread(const char *threadName, uint8_t priority, void (*Thread)(void *), void *Arg, uint16_t stack_size)
{
    pthread_t tid;
    pthread_attr_t attr;
    pthread_attr_init(&attr);
    pthread_attr_setstacksize(&attr, stack_size);
    // priority ignored for simplicity, can be set with sched_param if needed
    int ret = pthread_create(&tid, &attr, (void *(*)(void *))Thread, Arg);
    pthread_setname_np(tid,threadName);
    pthread_attr_destroy(&attr);
    if (ret != 0)
        return 0;
    return (El_Thread_t)tid;
}

El_Mutex_t El_CreateMutex(const char *mutexName)
{
    pthread_mutex_t *mutex = (pthread_mutex_t *)El_Malloc(sizeof(pthread_mutex_t));
    pthread_mutexattr_t attr;
    pthread_mutexattr_init(&attr);
    pthread_mutexattr_settype(&attr, PTHREAD_MUTEX_RECURSIVE);
    pthread_mutex_init(mutex, &attr);
    pthread_mutexattr_destroy(&attr);
    return (El_Mutex_t)mutex;
}

El_Queue_t El_CreateQueue(const char *queueName, uint32_t queueItemSize, uint32_t maxItemLen)
{
	El_Queue_t q=xQueueCreate(maxItemLen,queueItemSize);
    return q;
}

typedef struct {
    timer_t timerid;
    void (*timercb)(void *arg);
    void *arg;
} PosixTimer_t;

static void PosixTimerHandler(union sigval sv)
{
    PosixTimer_t *pt = (PosixTimer_t *)sv.sival_ptr;
    if (pt && pt->timercb)
        pt->timercb(pt->arg);
}

El_Timer_t El_CreateTimer(const char *timerName, uint32_t timeout, void (*timercb)(void *arg), void *Arg)
{
    PosixTimer_t *pt = (PosixTimer_t *)El_Malloc(sizeof(PosixTimer_t));
    pt->timercb = timercb;
    pt->arg = Arg;

    struct sigevent sev;
    memset(&sev, 0, sizeof(sev));
    sev.sigev_notify = SIGEV_THREAD;
    sev.sigev_notify_function = PosixTimerHandler;
    sev.sigev_value.sival_ptr = pt;

    if (timer_create(CLOCK_REALTIME, &sev, &pt->timerid) != 0) {
        free(pt);
        return NULL;
    }

    struct itimerspec its;
    its.it_value.tv_sec = timeout / 1000;
    its.it_value.tv_nsec = (timeout % 1000) * 1000000;
    its.it_interval = its.it_value; // 周期性
    timer_settime(pt->timerid, 0, &its, NULL);

    return (El_Timer_t)pt;
}

El_Semaphore_t El_CreateSemaphore(const char *SemaphoreName)
{
    sem_t *sem = (sem_t *)El_Malloc(sizeof(sem_t));
    sem_init(sem, 0, 0);
    return (El_Semaphore_t)sem;
}

void El_DeleteThread(El_Thread_t thread)
{
    // POSIX线程不能被外部删除，只能自己退出
    // 可用pthread_cancel，但不推荐
}

void El_DeleteMutex(El_Mutex_t mutex)
{
    pthread_mutex_destroy((pthread_mutex_t *)mutex);
    free(mutex);
}

void El_DeleteQueue(El_Queue_t queue)
{
    vQueueDelete((QueueHandle_t)queue);
}

void El_DeleteSemaphore(El_Semaphore_t sem)
{
    sem_destroy((sem_t *)sem);
    free(sem);
}

void El_DeleteTimer(El_Timer_t timer)
{
    PosixTimer_t *pt = (PosixTimer_t *)timer;
    timer_delete(pt->timerid);
    free(pt);
}

void El_ThreadStart(El_Thread_t thread, int isIsr)
{
    // POSIX线程创建后自动运行，无需手动启动
}

void El_TimerStart(El_Timer_t timer, uint16_t interval, int isIsr)
{
    PosixTimer_t *pt = (PosixTimer_t *)timer;
    struct itimerspec its;
    its.it_value.tv_sec = interval / 1000;
    its.it_value.tv_nsec = (interval % 1000) * 1000000;
    its.it_interval = its.it_value;
    timer_settime(pt->timerid, 0, &its, NULL);
}

void El_TimerReset(El_Timer_t timer, int isIsr)
{
    El_TimerStart(timer, 0, isIsr);
}

void El_TimerStop(El_Timer_t timer, int isIsr)
{
    PosixTimer_t *pt = (PosixTimer_t *)timer;
    struct itimerspec its = {0};
    timer_settime(pt->timerid, 0, &its, NULL);
}

QueueState El_TakeSemaphore(El_Semaphore_t sem, uint32_t timeout, int isIsr)
{
    int ret;
    if (timeout == 0xFFFFFFFF) {
        ret = sem_wait((sem_t *)sem);
    } else {
        struct timespec ts;
        clock_gettime(CLOCK_REALTIME, &ts);
        ts.tv_sec += timeout / 1000;
        ts.tv_nsec += (timeout % 1000) * 1000000;
        if (ts.tv_nsec >= 1000000000) {
            ts.tv_sec += 1;
            ts.tv_nsec -= 1000000000;
        }
        ret = sem_timedwait((sem_t *)sem, &ts);
    }
    return ret == 0 ? QueueState_OK : QueueState_Timeout;
}

QueueState El_ReleaseSemaphore(El_Semaphore_t sem, int isIsr)
{
    int r=sem_post((sem_t *)sem);
    return r==0?QueueState_OK:QueueState_Full;
}

QueueState El_ResetSemaphore(El_Semaphore_t sem, int isIsr)
{
    // POSIX信号量没有直接reset，只能循环取到0
    int sval;
    while (sem_getvalue((sem_t *)sem, &sval) == 0 && sval > 0)
        sem_trywait((sem_t *)sem);
    return QueueState_OK;
}

bool El_TakeMutex(El_Mutex_t mutex, uint32_t timeout, int isIsr)
{
    int ret;
    if (timeout == 0xFFFFFFFF) {
        ret = pthread_mutex_lock((pthread_mutex_t *)mutex);
    } else {
        struct timespec ts;
        clock_gettime(CLOCK_REALTIME, &ts);
        ts.tv_sec += timeout / 1000;
        ts.tv_nsec += (timeout % 1000) * 1000000;
        if (ts.tv_nsec >= 1000000000) {
            ts.tv_sec += 1;
            ts.tv_nsec -= 1000000000;
        }
        ret = pthread_mutex_timedlock((pthread_mutex_t *)mutex, &ts);
    }
    return ret == 0;
}

bool El_ReleaseMutex(El_Mutex_t mutex, int isIsr)
{
    return pthread_mutex_unlock((pthread_mutex_t *)mutex) == 0;
}

// POSIX队列实现（简化版）
QueueState El_ReceiveQueue(El_Queue_t queue, void *item, uint32_t itemlen, uint32_t timeout, int isIsr)
{
	BaseType_t r=xQueueReceive((QueueHandle_t)queue, item, timeout);
    return r==pdTRUE?QueueState_OK:QueueState_Timeout;
}

QueueState El_SendQueue(El_Queue_t queue, void *item, uint32_t itemlen, int isIsr)
{
	BaseType_t r=xQueueSend((QueueHandle_t)queue, item);
    return r==pdTRUE?QueueState_OK:QueueState_Full;
}

QueueState El_ResetQueue(El_Queue_t queue, int isIsr)
{
    xQueueReset((QueueHandle_t)queue);
    return QueueState_OK;
}

uint32_t El_QueueSpacesAvailable(El_Queue_t queue, int isIsr)
{
    UBaseType_t space = uxQueueSpacesAvailable((QueueHandle_t)queue);
    return space;
}

void * El_Malloc(uint32_t size)
{
    return kmm_malloc(size);
}

void El_Free(void *ptr)
{
    kmm_free(ptr);
}

void El_Memcpy(void *d, const void *s, uint32_t size)
{
    memcpy(d, s, size);
}

void El_Memset(void* d, int v, uint32_t size)
{
    memset(d, v, size);
}

uint32_t El_GetTick(int isIsr)
{
    struct timespec ts;
    clock_gettime(CLOCK_MONOTONIC, &ts);
    return (uint32_t)(ts.tv_sec * 1000 + ts.tv_nsec / 1000000);
}

#ifdef __cplusplus
}
#endif