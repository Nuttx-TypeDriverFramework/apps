#ifndef ICS_NATIVEAOT_H
#define ICS_NATIVEAOT_H

//定义NATIVEAOT 进程环境变量结构体

struct NativeAotProcessEnvironment
{
    const char *Key;
    const char *Value;
};

int nativeaot_main(int argc, char *argv[]);
bool ics_nativeaot_gc_set_segment_align(size_t align);
void ics_nativeaot_set_environment(NativeAotProcessEnvironment *env, size_t count);
#endif