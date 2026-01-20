$(document).ready(() => {
    const isPhone = $("[name='IsPhone']").val();
    switchActiveControl(isPhone);
    $('.auth_type').change((e) => {
        e.stopPropagation()
        $("[name='IsPhone']").val(e.target.value)
        switchActiveControl(e.target.value)
    })
    function switchActiveControl(isPhone) {
        const bas = isPhone==='true'
        if (bas) {
            console.log('selected phone')
            $('.email-row').addClass('d-none')
            $('.phone-row').removeClass('d-none')
        }
        else {
            console.log('selected email')
            $('.email-row').removeClass('d-none')
            $('.phone-row').addClass('d-none')
        }
    }
})